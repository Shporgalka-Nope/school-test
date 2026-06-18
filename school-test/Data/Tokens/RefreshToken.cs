using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace school_test.Data.Tokens
{
    /// <summary>
    /// Class representing a Refresh-Token
    /// </summary>
    public class RefreshToken: IParsable<RefreshToken>
    {
        /// <summary>
        /// Token string value
        /// </summary>
        private string _token;

        
        /// <summary>
        /// Expiration date of the token
        /// </summary>
        private readonly DateTimeOffset _expires;
        public DateTimeOffset Expires => _expires;
        

        /// <summary>
        /// Constructor for Refresh-Token
        /// </summary>
        /// <param name="token">string value of the refresh-token</param>
        /// <param name="isPersistent">if true, will add 30 days untill token expires, otherwise will add 7</param>
        public RefreshToken(string token)
        {
            _token = token;
            _expires = DateTimeOffset.UtcNow.AddDays(7);
        }

        protected RefreshToken(string token, DateTimeOffset exp)
        {
            _token = token;
            _expires = exp;
        }

        /// <summary>
        /// Returns token and expiration date combined via : symbol
        /// </summary>
        /// <returns></returns>
        public override string ToString() => $"{_token}@{_expires}";

        public static RefreshToken Parse(string s, IFormatProvider? provider)
        {
            ArgumentNullException.ThrowIfNull(s);

            if (!TryParse(s, null, out RefreshToken result)) throw new FormatException();

            return result;
        }

        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out RefreshToken result)
        {
            result = null;

            if (string.IsNullOrWhiteSpace(s)) return false;

            string[] parts = s.Split('@');
            if (parts.Length != 2) return false;

            provider ??= CultureInfo.InvariantCulture;

            if (!DateTime.TryParse(parts[1].Trim(), out DateTime dateTimeResult))
            {
                return false;
            }

            result = new RefreshToken(parts[0], dateTimeResult);
            return true;
        }
    }
}
