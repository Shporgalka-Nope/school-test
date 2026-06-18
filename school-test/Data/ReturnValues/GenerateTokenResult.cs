using System.Collections;
using System.Security.Claims;

namespace school_test.Data.ReturnValues
{
    /// <summary>
    /// Object containing Access-token and user claims
    /// </summary>
    public class GenerateTokenResult
    {
        /// <summary>
        /// Access-token as a string value
        /// </summary>
        public required string AccessToken { get; set; }

        /// <summary>
        /// List of user claims
        /// </summary>
        public IEnumerable<Claim>? Claims { get; set; }

    }
}
