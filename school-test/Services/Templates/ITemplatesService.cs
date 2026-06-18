namespace school_test.Services.Templates
{
    /// <summary>
    /// Creates templates out of .html files in the templates directory
    /// </summary>
    public interface ITemplatesService
    {
        /// <summary>
        /// Creates an email letter with given information
        /// </summary>
        /// <param name="emailSubject">Email subject that will be in the subject field and in the title of the email</param>
        /// <param name="body">Body text of the letter</param>
        /// <param name="link">Link to the resource of action</param>
        /// <returns>Task with string value representnig the rendered template</returns>
        /// <exception cref="FileNotFoundException"></exception>
        public Task<string> GetEmailTemplateAsync(string emailSubject, string body, string link);
    }
}
