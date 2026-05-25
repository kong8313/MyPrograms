using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvPerson
{
    public int Sid { get; set; }

    public string Name { get; set; }

    public string FullName { get; set; }

    public string Description { get; set; }

    public int ManualSelection { get; set; }

    public string PwdHashTxt { get; set; }

    public string PwdSaltTxt { get; set; }

    public bool? HasNewMessage { get; set; }

    public int? AutomaticSurveyId { get; set; }

    public int? AllowedChoices { get; set; }

    public bool IsLocked { get; set; }

    public DateTime? LockedDate { get; set; }

    public int AssignmentsListMode { get; set; }

    public int? CallGroupId { get; set; }

    public int CallCenterId { get; set; }

    public string Location { get; set; }

    public DateTime PwdSetDate { get; set; }

    public byte DialTypeId { get; set; }

    public byte Type { get; set; }

    public bool ImproperLogoutBbcc { get; set; }

    public bool EnableSoftphoneIntegration { get; set; }

    public bool PasswordNeedsChange { get; set; }

    public int? ManualSelectionOnLogin { get; set; }

    public byte? AllowedChoicesOnLogin { get; set; }

    public virtual BvSurvey AutomaticSurvey { get; set; }

    public virtual ICollection<BvMessageToPerson> BvMessageToPerson { get; set; } = new List<BvMessageToPerson>();

    public virtual BvPersonMonitoring BvPersonMonitoring { get; set; }

    public virtual BvCallGroup CallGroup { get; set; }
}
