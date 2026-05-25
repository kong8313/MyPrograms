using System.Collections.Generic;
using System.Linq;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api;

public enum CallManagementColumnKey
{
    InterviewId,
    TelephoneNumber,
    RespondentName,
    DialingMode,
    DialTypeName,
    TimeToCall,
    Priority,
    ExtendedStatusName,
    AssignedResourceName,
    TimezoneName,
    CallAttemptsCount,
    ShiftType,
    QuestionColumnsPosition, // this is not a real column key. it is collect information about order of all additional question variable columns among all columns
    ExpireTime,
    TimeOfLastCall,
    LastInterviewerName,
    AppointmentTime,
    AppointmentExpiration,
    CallState,
    ReviewStatus
}

public class CallManagementView
{
    public string Name;

    public List<CallManagementColumnKey> Columns;

    public bool IsDefault;

    public CallManagementView()
    {
    }

    public CallManagementView(BvCallManagementView dbModel)
    {
        Name = dbModel.Name;
        IsDefault = dbModel.IsDefault;
        Columns = dbModel.Columns.Where(c => c.IsVisible).Select(c => (CallManagementColumnKey)(int)c.ColumnKey).ToList();
    }

    public BvCallManagementView ConvertToDbModel()
    {
        return new BvCallManagementView()
        {
            IsDefault = IsDefault,
            Name = Name,
            Columns = Columns.Select(c => new BvCallManagementColumn()
            {
                ColumnKey = (BvCallManagementColumnKey)(int)c,
                IsVisible = true
            }).ToList()
        };
    }
}