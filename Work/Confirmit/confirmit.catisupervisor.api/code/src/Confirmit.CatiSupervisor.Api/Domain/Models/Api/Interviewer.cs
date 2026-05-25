using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using MultimodeSupervisorService;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using AgentType = MultimodeSupervisorService.AgentType;
using DialType = MultimodeSupervisorService.DialType;
using TaskChoicePermissions = MultimodeSupervisorService.TaskChoicePermissions;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class Interviewer
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int CallCenterId { get; set; }
        public int? AutoSurveyId { get; set; }
        public string Location { get; set; }
        public int? CallGroupId { get; set; }
        public DialType DialType { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public AgentType AgentType { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public AgentTaskChoiceMode TaskChoiceMode { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public PersonAssignmentListMode AssignmentListMode { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public TaskChoicePermissions? Permissions { get; set; }


        public Interviewer(BvPerson person)
        {
            Name = person.Name;
            Description = person.Description;
            CallCenterId = person.CallCenterId;
            AutoSurveyId = person.AutomaticSurveyId;
            Location = person.Location;
            DialType = (DialType)person.DialTypeId;
            AgentType = (AgentType)person.Type;
            TaskChoiceMode = (AgentTaskChoiceMode)person.ManualSelection;
            AssignmentListMode = (PersonAssignmentListMode)person.AssignmentsListMode;
            if (person.AllowedChoices != null) Permissions = (TaskChoicePermissions)person.AllowedChoices;
            CallGroupId = person.CallGroupId;
        }

        public Interviewer()
        {
        }
    }

    public class CreateInterviewerModel : Interviewer
    {
        public string Password { get; set; }
        public int[] ParentGroups { get; set; }
    }

    public class UpdateInterviewerModel : CreateInterviewerModel
    {
        public int Id { get; set; }
    }

    public class GetInterviewerModel : Interviewer
    {
        public int Id { get; set; }
        public string FullName { get; set; }

        public GetInterviewerModel()
        {
        }

        public GetInterviewerModel(BvPerson person) : base(person)
        {
            Id = person.Sid;
            FullName = person.FullName;
        }
    }

    public class InterviewersListItem
    {
        [Key] public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool LoggedIn { get; set; }
        public AgentTaskChoiceMode AgentTaskChoiceMode { get; set; }
        public int? AllowedChoices { get; set; }
        public string ProjectId { get; set; }
        public bool IsLocked { get; set; }
        public DateTime? LockedDate { get; set; }
        public int? CallGroupId { get; set; }
        public string CallGroupName { get; set; }
        public string Location { get; set; }
        public DialType DialType { get; set; }
        public AgentType AgentType { get; set; }
        public string GroupNamesJson { get; set; }
    }
}