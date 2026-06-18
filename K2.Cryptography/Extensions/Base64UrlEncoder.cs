namespace K2.Cryptography.Extensions
{
    public static class Base64UrlEncoder
    {
        public static string Encode(this byte[] bytes)
        {
            return Convert.ToBase64String(bytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        public static byte[] Decode(this string base64string)
        {
            base64string
                .Replace('_', '/')
                .Replace('-', '+');

            switch (base64string.Length % 4)
            {
                case 2:
                    base64string += "==";
                    break;
                case 3:
                    base64string += "=";
                    break;
            }

            return Convert.FromBase64String(base64string);
        }
    }
}
