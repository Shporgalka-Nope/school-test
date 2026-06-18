using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Protocols.Configuration;
using MimeKit;
using school_test.Data.ReturnValues;
using school_test.Services.Templates;
using Flurl;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using school_test.Models;
using school_test.Data.Consts;

namespace school_test.Services.Email
{
    public class EmailService : IEmailService
    {
        private IConfiguration _configuration;
        private ITemplatesService _templatesService;
        private UserManager<ApplicationUser> _userManager;
        public EmailService(
            IConfiguration configuration, 
            ITemplatesService templatesService, 
            UserManager<ApplicationUser> userManager)
        {
            _configuration = configuration;
            _templatesService = templatesService;
            _userManager = userManager;
        }
        public async Task SendEmailVerification(string receiverEmail, string token)
        {
            string? address = _configuration["Cors:ClientAddress"] 
                ?? throw new InvalidConfigurationException("ClientAddress config value is invalid");
            string encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(address));

            string url = address.AppendPathSegments("VerifyEmail", encodedToken);
            
            string render = await _templatesService.GetEmailTemplateAsync("Подтверждение почты", 
                "Для завершения подтверждения почты откройте ссылку ниже",
                url);
            await SendEmail(receiverEmail, "Подтвердите почту.", render);

        }

        private async Task SendEmail(string receiverEmail, string emailSubject, string templateRender)
        {
            IConfigurationSection? smtpSettings = _configuration.GetSection("SMTP");
            if (smtpSettings == null) { throw new Exception("SMTP configuration is empty"); }

            MimeMessage message = new MimeMessage();
            message.From.Add(new MailboxAddress(smtpSettings["senderName"], smtpSettings["senderEmail"]!));
            message.To.Add(new MailboxAddress("", receiverEmail));
            message.Subject = emailSubject;

            message.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = templateRender
            };

            using SmtpClient client = new SmtpClient();
            int port = int.Parse(smtpSettings["serverPort"]!);
            await client.ConnectAsync(
                smtpSettings["serverAddress"]!, 
                port,
                port == 587 ? SecureSocketOptions.StartTls : SecureSocketOptions.SslOnConnect);

            await client.AuthenticateAsync(smtpSettings["senderEmail"]!, smtpSettings["serverPassword"]!);

            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public async Task<ValidationResult<ApplicationUser>> ValidateUser(string userEmail)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null)
            {
                return ValidationResult<ApplicationUser>.Failed(
                    ResponseFailureConst.UserNotFoundByEmail,
                    StatusCodes.Status404NotFound);
            }
            if (await _userManager.IsEmailConfirmedAsync(user))
            {
                return ValidationResult<ApplicationUser>.Failed(
                    ResponseFailureConst.EmailConfirmed,
                    StatusCodes.Status400BadRequest);
            }

            return ValidationResult<ApplicationUser>.Success(user);
        }
    }
}
