using System;
using System.Net.Mail;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Feedback;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.WebServices.Email
{
    public class FeedbackMessageComposer : IFeedbackMessageComposer
    {
        private readonly LoggingSettingsProvider _loggingSettingsProvider;
        private readonly IUserInfoProvider _user;

        private string NewLine => Environment.NewLine;

        public FeedbackMessageComposer(LoggingSettingsProvider loggingSettingsProvider, IUserInfoProvider user)
        {
            _loggingSettingsProvider = loggingSettingsProvider;
            _user = user;
        }

        public MailMessage GetMailMessage(Feedback entity)
        {
            var mailMessage = new MailMessage
            {
                Subject = $"{entity.ProductArea} user feedback",
                Body = GetBody(entity)
            };

            foreach (var address in _loggingSettingsProvider.NotificationEmailBCC.Split(";"))
            {
                if (!string.IsNullOrWhiteSpace(address))
                    mailMessage.Bcc.Add(address);
            }

            foreach (var address in _loggingSettingsProvider.FeedbackSupportEmailAddress.Split(";"))
            {
                if (!string.IsNullOrWhiteSpace(address))
                    mailMessage.To.Add(address);
            }

            return mailMessage;
        }

        private string GetBody(Feedback entity)
        {
            var result = $"Company name: {_user.NativeCompanyName}{NewLine}" +
            $"Company Id: {_user.NativeCompanyId}{NewLine}" +
            (_user.NativeCompanyId != _user.CompanyId ? $"Current company Id: {_user.CompanyId}{NewLine}" : "") +
            $"Authorized user login: {_user.UserName}{NewLine}" +
            $"Authorized user email: {_user.Email}{NewLine}" +
            $"Authorized user name: {_user.FullName}{NewLine}" +
            $"Contact email: {entity.ContactEmail}{NewLine}" +
            $"Contact name: {entity.ContactName}{NewLine}{NewLine}" +
            $"Summary:{NewLine}{entity.Summary}{NewLine}{NewLine}" +
            $"Description:{NewLine}{entity.Description}{NewLine}{NewLine}" +
            "NOTE: please do not reply to this email address as your reply will not be handled";

            return result;
        }
    }
}