using System.Collections.Concurrent;

namespace K2.Domain.OIDC
{
    public sealed class AuthorizationCodeStore
    {
        private readonly ConcurrentDictionary<string, AuthorizationCodeRecord> _codes = new();

        public void Store(AuthorizationCodeRecord record)
        {
            _codes[record.Code] = record;
        }

        public AuthorizationCodeRecord? Get(string code)
        {
            _codes.TryGetValue(code, out var record);
            return record;
        }

        public void MarkUsed(string code)
        {
            if (_codes.TryGetValue(code, out var record))
                record.Used = true;
        }
    }
}