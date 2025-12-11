using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;


namespace AspNetIdentity.WebApi.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendAsync(string destination, string subject, string body)
        {
            await configSendGridasync(destination, subject, body);
        }

        // Use NuGet to install SendGrid (Basic C# client lib)
        private async Task configSendGridasync(string destination, string subject, string body)
        {
            var myMessage = new SendGridMessage();

            myMessage.AddTo(new EmailAddress(destination));
            myMessage.SetFrom(new EmailAddress("taiseer@bitoftech.net", "Taiseer Joudeh"));
            myMessage.SetSubject(subject);
            myMessage.PlainTextContent = body;
            myMessage.HtmlContent = body;

            var apiKey = _configuration["emailService:Password"];

            // Create a SendGrid client for sending email.
            var client = new SendGridClient(apiKey);

            // Send the email.
            if (client != null)
            {
                await client.SendEmailAsync(myMessage);
            }
            else
            {
                //Trace.TraceError("Failed to create SendGrid client.");
                await Task.FromResult(0);
            }
        }
    }
}
