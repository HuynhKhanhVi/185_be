using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Providers;
using AIDI.Define;
using AIDI.Email.Controllers.CMSs;
using AIDI.JS.SendEmails;
using AIDI.Model.Config;
using AIDI.Model.Systems.SendEmails;
using Microsoft.AspNetCore.Mvc;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using AIDI.Core.Services.SettingSendEmails;
using AIDI.Model.Databases.SettingSendEmails;

namespace AIDI.Email.Controllers.Emails
{
    public class EmailController : CMSController
    {
        private readonly IEmailProvider _iEmailProvider;
        private readonly ISettingSendEmailService _iSettingSendEmailService;

        public EmailController(IHttpContextAccessor accessor, IEmailProvider iEmailProvider, ISettingSendEmailService iSettingSendEmailService) : base(accessor)
        {
            _iEmailProvider = iEmailProvider;
            _iSettingSendEmailService = iSettingSendEmailService;
        }

        [HttpPost("SendEmail")]
        [Authorize]
        public IActionResult SendEmail([FromForm] SendEmailJS sendEmailJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<IFormFile> files = Request.Form.Files.ToList();

                ResultSendEmailModel resultSendEmail;

                SettingSendEmailModel settingSendEmail = _iSettingSendEmailService.Get();

                if (settingSendEmail == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.SendEmail.SendFailure, headerLanguage), data: resultJs);
                }

                if (sendEmailJS.IsPostFile)
                {
                     resultSendEmail = _iEmailProvider.SendEmail1s(settingSendEmail.Email, settingSendEmail.Name, settingSendEmail.AppPasswordGoogle, userId, sendEmailJS.Subject, sendEmailJS.Content, sendEmailJS.Tos, sendEmailJS.IsBodyHTML, files, sendEmailJS.CCs, sendEmailJS.BCCs, sendEmailJS.TemplateSendEmailID);
                }
                else
                {
                    resultSendEmail = _iEmailProvider.SendEmail2s(settingSendEmail.Email, settingSendEmail.Name, settingSendEmail.AppPasswordGoogle, sendEmailJS.Token, userId, sendEmailJS.Subject, sendEmailJS.Content, sendEmailJS.Tos, sendEmailJS.IsBodyHTML, sendEmailJS.PathFiles, sendEmailJS.CCs, sendEmailJS.BCCs, sendEmailJS.TemplateSendEmailID);
                }

                if (resultSendEmail.Status == (int)SendEmailConstants.Statuses.Success)
                {
                    resultJs.status = 200;

                    resultJs.data = new
                    {
                        data = resultSendEmail
                    };

                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.SendEmail.SendSuccessfully, headerLanguage), data: resultJs);
                }
                else
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.SendEmail.SendFailure, headerLanguage), data: resultJs);
                }

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("messages")]
        public async Task<IActionResult> GetMessages(string accessToken, string lastHistoryId)
        {
            if (string.IsNullOrEmpty(accessToken)) return BadRequest("AccessToken is required");

            try
            {
                var gmailService = new GmailService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = GoogleCredential.FromAccessToken(accessToken),
                    ApplicationName = "Gmail Integration"
                });

                var historyReq = gmailService.Users.History.List("me");

                // Convert lastHistoryId from string to ulong? to match the expected type
                if (ulong.TryParse(lastHistoryId, out ulong parsedHistoryId))
                {
                    historyReq.StartHistoryId = parsedHistoryId;
                }
                else
                {
                    return BadRequest("Invalid lastHistoryId format. It must be a numeric value.");
                }

                var historyResponse = await historyReq.ExecuteAsync();
                var changes = historyResponse.History;

                if (changes == null || changes.Count == 0)
                    return Ok(new { data = (object)null });

                var lastMsgId = changes.Last().Messages?.LastOrDefault()?.Id;

                if (lastMsgId == null)
                    return Ok(new { data = (object)null });

                var message = await gmailService.Users.Messages.Get("me", lastMsgId).ExecuteAsync();

                var subject = message.Payload.Headers.FirstOrDefault(h => h.Name == "Subject")?.Value;
                var from = message.Payload.Headers.FirstOrDefault(h => h.Name == "From")?.Value;

                return Ok(new { data = new { header = subject, from = from } });
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error processing Gmail message: " + ex.Message);
                return StatusCode(500, new { error = "Internal Server Error" });
            }
        }
    }
}
