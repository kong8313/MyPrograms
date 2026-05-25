using System;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public static class MessagesToResponseConverter
    {
        public static ActionResult ToResponse(ValidatePersonMessage value)
        {
            switch (value)
            {
                case ValidatePersonMessage.Success:
                    return new NoContentResult();
                case ValidatePersonMessage.Unauthorized:
                    return new UnauthorizedResult();
                case ValidatePersonMessage.ExceededMaximumCatiInterviewersCount:
                    return new BadRequestObjectResult(new MessageData()
                    {
                        Message = MessageCode.ExceededMaximumCatiInterviewersCount
                    });
                case ValidatePersonMessage.PasswordExpired:
                    return new BadRequestObjectResult(new MessageData()
                    {
                        Message = MessageCode.PasswordExpired
                    });
                case ValidatePersonMessage.PasswordNeedsChange:
                    return new BadRequestObjectResult(new MessageData()
                    {
                        Message = MessageCode.PasswordNeedsChange
                    });
                default:
                    throw new ArgumentOutOfRangeException($"Unknown ValidatePersonMessage value:{value}");
            }

        }

        public static ActionResult ToResponse(ValidateNewPasswordResult value)
        {
            switch (value)
            {
                case ValidateNewPasswordResult.Success:
                    return new NoContentResult();
                case ValidateNewPasswordResult.NonCompliantPassword:
                    return new BadRequestObjectResult(new MessageData()
                    {
                        Message = MessageCode.NonCompliantPassword
                    });
                case ValidateNewPasswordResult.TheSamePassword:
                    return new BadRequestObjectResult(new MessageData()
                    {
                        Message = MessageCode.TheSamePassword
                    });
                case ValidateNewPasswordResult.TooShortPassword:
                    return new BadRequestObjectResult(new MessageData()
                    {
                        Message = MessageCode.TooShortPassword
                    });
                default:
                    throw new ArgumentOutOfRangeException($"Unknown ValidateNewPasswordResult value:{value}");

            }
        }

        public static ActionResult ToResponse(ValidateAppointmentMessage value)
        {
            switch (value)
            {
                case ValidateAppointmentMessage.Success:
                    return new NoContentResult();
                case ValidateAppointmentMessage.InvalidAppointmentDateTime:
                    return new BadRequestObjectResult(new MessageData {Message = MessageCode.InvalidAppointmentDateTime});
                case ValidateAppointmentMessage.InvalidExpirationDateTime:
                    return new BadRequestObjectResult(new MessageData { Message = MessageCode.InvalidExpirationDateTime });
                case ValidateAppointmentMessage.InvalidTimeZoneId:
                    return new BadRequestObjectResult("Invalid TimezoneId");
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value,
                        $"Unknown ValidateAppointmentMessage value:{value}");
            }
        }
    }
}
