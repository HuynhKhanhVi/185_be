using AIDI.Core.Services.Folders;
using AIDI.Core.Services.TemplateEmails;
using AIDI.Define;
using AIDI.Model.Databases.TemplateSendEmails;
using AIDI.Model.Systems.TemplateSendEmails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public interface ITemplateSendEmailUtil
    {
        public string GenerateTemplateInviteCalendar(TemplateSendEmailInviteCalendarModel templateSendEmailInviteCalendar);
    }

    public class TemplateSendEmailUtil : ITemplateSendEmailUtil
    {
        private readonly ITemplateSendEmailService _iTemplateSendEmailService;

        public TemplateSendEmailUtil(ITemplateSendEmailService iTemplateSendEmailService)
        {
            _iTemplateSendEmailService = iTemplateSendEmailService;
        }

        public string HandleTemplateProperty<T>(string content, T model)
        {
            string newContent = content;

            string propertyName = "";
            object propertyValue = null;

            foreach (PropertyInfo propertyInfo in model.GetType().GetProperties())
            {
                propertyName = propertyInfo.Name;
                propertyName = TemplateSendEmailConstants.FormatTemplateVariable(propertyName);
                propertyValue = propertyInfo.GetValue(model);

                newContent = newContent.Replace(propertyName, propertyValue != null ? propertyValue.ToString() : "");
            }

            return newContent;
        }

        public string GenerateTemplateInviteCalendar(TemplateSendEmailInviteCalendarModel templateSendEmailInviteCalendar)
        {
            TemplateSendEmailModel templateSendEmail = _iTemplateSendEmailService.GetTemplateByKey(TemplateSendEmailConstants.Keys.InviteCalendar);

            if (templateSendEmail == null)
            {
                return "";
            }

            string content = templateSendEmail.Content;

            content = HandleTemplateProperty<TemplateSendEmailInviteCalendarModel>(content, templateSendEmailInviteCalendar);

            return content;
        }
    }
}
