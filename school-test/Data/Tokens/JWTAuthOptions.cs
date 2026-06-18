using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace school_test.Data.Tokens
{
    public class JWTAuthOptions
    {
        public const string ISSUER = "OnlyTestServer";
        public const string AUDIENCE = "OnlyTestClient";
        private const string KEY = "asgfwkewfoilsdnxvowiehsl5rh_a&as";
        public static SymmetricSecurityKey GetSymmetricSecurityKey() =>
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KEY));
    }
}
