using IdentityProvider.Application.Auth.GetUsers;
using IdentityProvider.Application.Auth.Login;
using IdentityProvider.Application.Auth.Register;
using IdentityProvider.Application.Auth.Token;
using K2.Domain.OIDC;
using Microsoft.AspNetCore.Mvc;

namespace K2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class AuthController : ControllerBase
    {
        [ApiController]
        [Route("api/[controller]")]
        public sealed class AuthController(
        RegisterHandler _registerHandler,
        LoginHandler _loginHandler,
        GetUsersHandler _getUserHandler,
        AuthorizationCodeStore _authCodeStore) : ControllerBase
        {
            [HttpGet("authorize")]
            public async Task<IActionResult> Authorize(
                [FromQuery] string redirect_uri,
                [FromQuery] string client_id,
                [FromQuery] string scope,
                [FromQuery] string state,
                [FromQuery] string nonce,
                [FromQuery] string response_type,
                CancellationToken cancellationToken)
            {
                //var returnUrl = "";
                //var url = $"http://localhost:5173/login?returnUrl={returnUrl}";

                // check user logged in? if not login

                if (response_type != "code")
                {
                    return BadRequest("Only authZ code is supported");
                }

                if (!scope.Split(' ').Contains("openid"))
                {
                    return BadRequest("No openid scope provided");
                }

                var hasSession = Request.Cookies.ContainsKey("idp_session");

                // user login
                if (!hasSession)
                {
                    var originalAuthorizeUrl = $"{Request.Scheme}://{Request.Host}{Request.Path}{Request.QueryString}";

                    var loginUrl = $"http://localhost:5174/login?returnUrl={Uri.EscapeDataString(originalAuthorizeUrl)}";
                    Console.WriteLine("Redirecting to login... client-side");
                    return Redirect(loginUrl);
                }

                // create  authZ code
                var code = Guid.NewGuid().ToString("N");

                var subject = Request.Cookies["idp_session"];

                _authCodeStore.Store(new AuthorizationCodeRecord
                {
                    Code = code,
                    ClientId = client_id,
                    RedirectUri = redirect_uri,
                    Scope = scope,
                    Nonce = nonce,
                    Subject = subject,
                    ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(5),
                    Used = false
                });

                // client -> /token with code + verifier
                var callbackUrl = $"{redirect_uri}?code={Uri.EscapeDataString(code)}&state={Uri.EscapeDataString(state)}";
                // idp -> access_token + id_token

                // client -> resource server with access_token
                return Redirect(callbackUrl);
            }

            [HttpGet("all")]
            public async Task<IActionResult> GetUsers(CancellationToken cancellationToken)
            {
                var result = await _getUserHandler.HandleAsync(cancellationToken);

                if (result is null)
                {
                    return BadRequest("No users found.");
                }

                return Ok(result);
            }

            [HttpPost("register")]
            public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken cancellationToken)
            {
                var result = await _registerHandler.HandleAsync(new RegisterCommand(command.Email, command.Password, command.DisplayName), cancellationToken);

                if (!result.Succeeded)
                {
                    return BadRequest(new
                    {
                        errors = result.Errors
                    });
                }

                return Ok($"Registered user: {result?.Data?.DisplayName} with Id: {result?.Data?.UserId}");
            }

            [HttpPost("token")]
            public async Task<IActionResult> Token([FromBody] TokenRequest request)
            {
                if (request.grant_type != "authorization_code")
                {
                    return BadRequest("Invalid grant_type");
                }

                // TODO:
                // 1. Find authorization code in DB/cache.
                var codeRecord = _authCodeStore.Get(request.code);

                // 2. Check code exists.
                if (codeRecord is null)
                {
                    return BadRequest("Invalid AuthZ code");
                }
                // 3. Check not expired.
                if (codeRecord.ExpiresAt < DateTimeOffset.UtcNow)
                {
                    return BadRequest("Authorization code has expired.");
                }

                // 4. Check not already used.
                if (codeRecord.Used)
                {
                    return BadRequest("Authorization code has already been used.");
                }
                // 5. Check client_id matches.
                if (codeRecord.ClientId != request.client_id)
                {
                    return BadRequest("client_id does not match authorization code.");
                }

                // 6. Check redirect_uri matches the one used in /authorize.
                if (codeRecord.RedirectUri != request.redirect_uri)
                {
                    return BadRequest("redirect_uri does not match authorization code.");
                }
                // 7. Later: verify PKCE code_verifier.

                // 8. Mark code as used.
                _authCodeStore.MarkUsed(request.code);
                // 9. Issue access_token.

                // 10. Issue id_token with nonce from original authorize request.

                return Ok(new
                {
                    token_type = "Bearer",
                    expires_in = 3600,
                    access_token = "mock-access-token",
                    id_token = "mock-id-token"
                });
            }

            [HttpPost("login")]
            public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
            {
                var result = await _loginHandler.HandleAsync(command, cancellationToken);

                if (!result.Succeeded)
                {
                    return Unauthorized(new
                    {
                        errors = result.Errors
                    });
                }

                Response.Cookies.Append(
                    "idp_session",
                    Guid.NewGuid().ToString("N"),
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.None,
                        Expires = DateTimeOffset.UtcNow.AddHours(1)
                    });

                return Ok(new
                {
                    data = result.Data,
                    message = "Logged in."
                });
            }
        }
    }
}
