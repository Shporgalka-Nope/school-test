namespace school_test.Data.Consts
{
    /// <summary>
    /// Constants representing request failure reasons
    /// </summary>
    public static class ResponseFailureConst
    {
        /// <summary>
        /// String representation of invalid user credentials error
        /// </summary>
        public const string UserCredsAreInvalid = "user-credentials-are-invalid";

        /// <summary>
        /// String representation of invalid token error
        /// </summary>
        public const string TokenInvalid = "token-invalid";

        /// <summary>
        /// String representation of locked out user error
        /// </summary>
        public const string UserLockedOut = "user-locked-out";

        /// <summary>
        /// String representation of search by email failure
        /// </summary>
        public const string UserNotFoundByEmail = "user-not-found-by-email";

        public const string UserNotFoundById = "user-not-found-by-id";

        /// <summary>
        /// String representation of email verification failure
        /// </summary>
        public const string EmailConfirmed = "email-already-confirmed";

        /// <summary>
        /// String representation of email verification requirement
        /// </summary>
        public const string EmailNotConfirmed = "email-not-confirmed";
    }
}
