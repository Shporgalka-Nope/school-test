namespace school_test.Data.ReturnValues
{
    /// <summary>
    /// Authentication validation error class
    /// </summary>
    public class ValidationResult<T>
    {
        /// <summary>
        /// Represenation of validation result
        /// </summary>
        public bool IsSuccess { get; }

        /// <summary>
        /// Error message to display
        /// </summary>
        public string ErrorMessage { get; }

        /// <summary>
        /// Statuscode for Http response
        /// </summary>
        public int StatusCode { get; }

        public T Value { get; }

        protected ValidationResult(bool isSuccess,  
            string errorMessage,  
            int statusCode,
            T value)
        {
            IsSuccess = isSuccess;
            ErrorMessage = errorMessage;
            StatusCode = statusCode;
            Value = value;
        }

        /// <summary>
        /// Creates a success validation result object
        /// </summary>
        /// <returns></returns>
        public static ValidationResult<T> Success(T value) => new(true, string.Empty, 200, value);

        /// <summary>
        /// Creates a failed validation result object
        /// </summary>
        /// <param name="errorMessage">Message with information about error</param>
        /// <param name="statusCode">Http statuscode</param>
        /// <returns></returns>
        public static ValidationResult<T> Failed(string errorMessage, int statusCode) 
            => new(false, errorMessage, statusCode, default!);

    }
}
