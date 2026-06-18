using Scriban;

namespace school_test.Services.Templates
{
    public class TemplatesService : ITemplatesService
    {
        private ILogger<TemplatesService> _logger;
        public TemplatesService(ILogger<TemplatesService> logger)
        {
            _logger = logger;
        }
        public async Task<string> GetEmailTemplateAsync(string emailSubject, string body, string link)
        {
            string templatePath = Path.Combine(AppContext.BaseDirectory, "Data", "EmailLetters", "verifyEmail.html");
            string templateContent = string.Empty;
            string render = string.Empty;
            try
            {
                templateContent = await File.ReadAllTextAsync(templatePath);
            }
            catch (FileNotFoundException ex)
            {
                _logger.LogError(ex, "Template file not found, client will recieve an error string");
                templateContent = "Ошибка шаблона, попробуйте позже ещё раз. Если вы видите эту ошибку не в первый раз, пожалуйста сообщите о ней системному администратору.";
            }
            finally
            {
                Template scribanTemplate = Template.Parse(templateContent);
                render = await scribanTemplate.RenderAsync(
                    new { subject = emailSubject, 
                        bodytext = body, 
                        emailverificationlink = link, 
                        datetime = DateTime.UtcNow.ToString() });
            }
            return render;

        }
    }
}
