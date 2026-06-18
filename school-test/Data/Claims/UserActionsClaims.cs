namespace school_test.Data.Claims
{
    /// <summary>
    /// Набор прав для действий с аккаунтами пользователей
    /// </summary>
    public static class UserActionsClaims
    {
        /// <summary>
        /// Type value for user actions claim. Obtaining any of these allows to access user list page
        /// </summary>
        public const string ClaimType = "User";

        /// <summary>
        /// Access to create new user accounts
        /// </summary>
        public const string CanCreateUser = "CanCreateUser";

        /// <summary>
        /// Access to edit existing user accounts
        /// </summary>
        public const string CanEditUser = "CanEditUser";

        /// <summary>
        /// Access to delete (permanently) exsisting user accounts
        /// </summary>
        public const string CanDeleteUser = "CanDeleteUser";

        /// <summary>
        /// Access to ban existing user accounts without permanently deleting them
        /// </summary>
        public const string CanBanUser = "CanBanUser";
    }
}
