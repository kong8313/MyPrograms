using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;


public class BvCallManagementViews
{
    public List<BvCallManagementView> Views { get; set; }
}

public enum BvCallManagementColumnKey
{
    InterviewID,
    TelephoneNumber,
    RespondentName,
    DialingMode,
    DialTypeId,
    TimeText,
    Priority,
    StateName,
    Resource,
    TimezoneName,
    AttemptNumber,
    ShiftType,
    QuestionColumnsPosition, // this is not a real column key. it is collect information about order of all additional question variable columns among all columns
    ExpireTimeText,
    LastCallTimeText,
    LastInterviewerName,
    ApptTimeText,
    ExpTimeText,
    CallState,
    ReviewStatus
}


public class BvCallManagementView
{
    public string Name;

    public List<BvCallManagementColumn> Columns;

    public bool IsDefault;
}


public class BvCallManagementColumn
{
    public BvCallManagementColumnKey ColumnKey;

    public bool IsVisible;
}