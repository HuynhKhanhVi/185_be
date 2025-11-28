
using AIDI.Core.Services.LogSendEmails;
using AIDI.Core.Utils;
using AIDI.Define;
using AIDI.Helper;
using AIDI.Model.Config;
using AIDI.Model.Systems.SendEmails;
using Microsoft.AspNetCore.Http;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Xml.Linq;
using static AIDI.Define.ConfigConstants;

namespace AIDI.Core.Providers
{
    public interface IEmailProvider
    {
        bool Send(string toEmail, string subject, string content);
        // Task Execute();

        Task<bool> SendGrid(string toEmail, string subject, string content);

        ResultSendEmailModel SendEmail1s(string from, string name, string appPasswordGoogle, string userId, string subject, string htmlContent, List<string> toEmails, bool isBodyHTML = true, List<IFormFile> files = null, List<string> ccEmails = null, List<string> bccEmails = null, string templateSendEmailID = null);

        ResultSendEmailModel SendEmail2s(string from, string name, string appPasswordGoogle, string token, string userId, string subject, string htmlContent, List<string> toEmails, bool isBodyHTML = true, List<PathFileSendEmailModel> pathFiles = null, List<string> ccEmails = null, List<string> bccEmails = null, string templateSendEmailID = null);
    }

    public class EmailProvider : IEmailProvider
    {
        private IAppSettings _appsettings;
        private readonly ILogSendEmailService _iLogSendEmailService;

        public EmailProvider(IAppSettings appSettings, ILogSendEmailService iLogSendEmailService)
        {
            _appsettings = appSettings;
            _iLogSendEmailService = iLogSendEmailService;
        }

        public bool Send(string toEmail,string subject, string content)
        {
            try
            {
                MailMessage mailMessage = new MailMessage();

                SmtpClient smtpClient = new SmtpClient();

                mailMessage.From = new MailAddress(_appsettings.EmailMask);
                mailMessage.To.Add(new MailAddress(toEmail));
                mailMessage.Subject = subject;
                mailMessage.IsBodyHtml = true; //to make message body as html  
                mailMessage.Body = content;

                smtpClient.Port = 587;
                smtpClient.Host = "smtp.gmail.com"; //for gmail host  
                smtpClient.EnableSsl = true;
                smtpClient.UseDefaultCredentials = false;

                smtpClient.Credentials = new NetworkCredential(_appsettings.EmailAccount, _appsettings.EmailPassword);

                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;

                smtpClient.Send(mailMessage);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> SendGrid(string toEmail, string subject, string content)
        {
            try
            {
                Environment.SetEnvironmentVariable("SENDGRID_API_KEY", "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");

                string apiKey = Environment.GetEnvironmentVariable("SENDGRID_API_KEY");

                SendGridClient sendGridClient = new SendGridClient(apiKey);

                SendGridMessage sendGridMessage = new SendGridMessage()
                {
                    From = new EmailAddress("tranduyphong27121995@gmail.com", "Clevery"),
                    Subject = subject,
                    HtmlContent = content
                };

                sendGridMessage.AddTo(new EmailAddress(toEmail, toEmail));

                Response response = await sendGridClient.SendEmailAsync(sendGridMessage);

                if (response == null)
                {
                    return false;
                }

                if (!response.IsSuccessStatusCode || response.StatusCode != HttpStatusCode.Accepted)
                {
                    return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        //public async Task Execute()
        //{
        //    var apiKey = Environment.GetEnvironmentVariable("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");
        //    var client = new SendGridClient(apiKey);
        //    var from = new EmailAddress("test@example.com", "Example User");
        //    var subject = "Sending with SendGrid is Fun";
        //    var to = new EmailAddress("test@example.com", "Example User");
        //    var plainTextContent = "and easy to do anywhere, even with C#";
        //    var htmlContent = "<strong>and easy to do anywhere, even with C#</strong>";
        //    var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
        //    var response = await client.SendEmailAsync(msg);
        //}

        //public async Task<ResultSendEmailModel> SendEmails(string subject, string plainText, string htmlContent, List<string> toEmails, List<IFormFile> files = null, List<string> ccEmails = null, List<string> bccEmails = null)
        //{
        //    ResultSendEmailModel resultSendEmail = new ResultSendEmailModel();

        //    try
        //    {
        //        string apiKey = _appsettings.SendMail.ApiKey;
        //        string name = _appsettings.SendMail.Name;
        //        string from = _appsettings.SendMail.Email;

        //        SendGridClient sendGridClient = new SendGridClient(apiKey);

        //        EmailAddress emailAddressFrom = new EmailAddress(from, name);

        //        List<EmailAddress> emailAddressTos = (toEmails ?? new List<string>()).Select(email => new EmailAddress(email)).ToList();

        //        List<EmailAddress> emailAddressCcs = (ccEmails ?? new List<string>()).Select(email => new EmailAddress(email)).ToList();

        //        List<EmailAddress> emailAddressBccs = (bccEmails ?? new List<string>()).Select(email => new EmailAddress(email)).ToList();

        //        SendGridMessage sendGridMessage = new SendGridMessage()
        //        {
        //            From = emailAddressFrom,
        //            Subject = subject,
        //            PlainTextContent = plainText,
        //            HtmlContent = htmlContent,

        //        };

        //        sendGridMessage.AddTos(emailAddressTos);

        //        if (emailAddressCcs.Any())
        //        {
        //            sendGridMessage.AddCcs(emailAddressCcs);
        //        }

        //        if (emailAddressBccs.Any())
        //        {
        //            sendGridMessage.AddBccs(emailAddressBccs);
        //        }

        //        if (files != null && files.Count > 0)
        //        {
        //            foreach (IFormFile file in files)
        //            {
        //                using MemoryStream memoryStream = new MemoryStream();

        //                await file.CopyToAsync(memoryStream);

        //                byte[] fileBytes = memoryStream.ToArray();

        //                string fileBase64 = Convert.ToBase64String(fileBytes);

        //                sendGridMessage.AddAttachment(file.FileName, fileBase64);
        //            }
        //        }

        //        Response response = await sendGridClient.SendEmailAsync(sendGridMessage);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            resultSendEmail.Status = (int)SendEmailConstants.Statuses.Success;
        //        }
        //        else
        //        {
        //            resultSendEmail.Status = (int)SendEmailConstants.Statuses.Failure;
        //        }

        //        return resultSendEmail;
        //    }
        //    catch 
        //    {
        //        resultSendEmail.Status = (int)SendEmailConstants.Statuses.Error;

        //        return resultSendEmail;
        //    }
        //}

        private ResultSendEmailModel SendEmails(string from, string name, string appPasswordGoogle, string token, string userId, string subject, string htmlContent, List<string> toEmails, bool isBodyHTML = true, List<System.Net.Mail.Attachment> attachments = null, List<string> ccEmails = null, List<string> bccEmails = null, string templateSendEmailID = null)
        {
            ResultSendEmailModel resultSendEmail = new ResultSendEmailModel();

            string logSendEmailID = "";

            try
            {
                MailMessage mailMessage = new MailMessage();

                mailMessage.From = new MailAddress(from, name);

                for (int i = 0; i < toEmails.Count; i++)
                {
                    mailMessage.To.Add(toEmails[i]);
                }

                if (ccEmails != null && ccEmails.Count > 0)
                {
                    for (int i = 0; i < ccEmails.Count; i++)
                    {
                        mailMessage.CC.Add(ccEmails[i]);
                    }
                }

                if (bccEmails != null && bccEmails.Count > 0)
                {
                    for (int i = 0; i < bccEmails.Count; i++)
                    {
                        mailMessage.Bcc.Add(bccEmails[i]);
                    }
                }

                mailMessage.Subject = subject;
                mailMessage.Body = htmlContent;
                mailMessage.IsBodyHtml = isBodyHTML;

                System.Net.Mail.Attachment attachment = null;

                if (attachments != null && attachments.Count > 0)
                {
                    for (int i = 0; i < attachments.Count; i++)
                    {
                        attachment = attachments[i];

                        mailMessage.Attachments.Add(attachment);
                    }
                }

                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);

                smtpClient.EnableSsl = true;
                smtpClient.Credentials = new NetworkCredential(from, appPasswordGoogle);

                logSendEmailID = _iLogSendEmailService.Create(subject, htmlContent, LogSendEmailConstants.Statuses.Sending, from, string.Join("|", toEmails), null, templateSendEmailID, userId);

                smtpClient.Send(mailMessage);

                _iLogSendEmailService.UpdateSuccess(logSendEmailID, userId);

                resultSendEmail.Status = (int)SendEmailConstants.Statuses.Success;

                resultSendEmail.Message = "Send email successfully";

                return resultSendEmail;
            }
            catch (Exception ex)
            {
                _iLogSendEmailService.UpdateFailure(logSendEmailID, userId);

                resultSendEmail.Status = (int)SendEmailConstants.Statuses.Error;

                resultSendEmail.Message = ex.ToString();

                return resultSendEmail;
            }
        }

        public ResultSendEmailModel SendEmail1s(string from, string name, string appPasswordGoogle, string userId, string subject, string htmlContent, List<string> toEmails, bool isBodyHTML = true, List<IFormFile> files = null, List<string> ccEmails = null, List<string> bccEmails = null, string templateSendEmailID = null)
        {
            List<System.Net.Mail.Attachment> attachments = new List<System.Net.Mail.Attachment>();

            System.Net.Mail.Attachment attachment = null;

            Stream stream = null;

            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    stream = files[i].OpenReadStream();

                    attachment = new System.Net.Mail.Attachment(stream, files[i].FileName, files[i].ContentType);

                    attachments.Add(attachment);
                }
            }

            ResultSendEmailModel resultSendEmail = SendEmails(from, name, appPasswordGoogle, null, userId, subject, htmlContent, toEmails, isBodyHTML, attachments, ccEmails, bccEmails, templateSendEmailID);

            return resultSendEmail;
        }

        public ResultSendEmailModel SendEmail2s(string from, string name, string appPasswordGoogle, string token, string userId, string subject, string htmlContent, List<string> toEmails, bool isBodyHTML = true, List<PathFileSendEmailModel> pathFiles = null, List<string> ccEmails = null, List<string> bccEmails = null, string templateSendEmailID = null)
        {
            List<System.Net.Mail.Attachment> attachments = new List<System.Net.Mail.Attachment>();

            System.Net.Mail.Attachment attachment = null;

            string path = "";
            MemoryStream memoryStream = null;

            if (pathFiles != null && pathFiles.Count > 0)
            {
                for (int i = 0; i < pathFiles.Count; i++)
                {
                    path = pathFiles[i].Path;

                    if (pathFiles[i].Type == SendEmailConstants.PathFileTypes.Global)
                    {
                         memoryStream = HttpClientUtil.GetFileToStream(path).Result;

                        attachment = new System.Net.Mail.Attachment(memoryStream, UrlHelper.GetFileNameFromUrl(path));
                    }
                    else
                    {
                        attachment = new System.Net.Mail.Attachment(path);
                    }

                    attachments.Add(attachment);
                }
            }

            ResultSendEmailModel resultSendEmail = SendEmails(from, name, appPasswordGoogle, token, userId, subject, htmlContent, toEmails, isBodyHTML, attachments, ccEmails, bccEmails, templateSendEmailID);

            return resultSendEmail;
        }
    }
}
