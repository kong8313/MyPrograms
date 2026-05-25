using Confirmit.CatiSupervisor.Api.Common.Enums;
using System.Text.Json.Serialization;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey
{
    public class AssignmentItem
    {
        public string Name;
        public int? Type;
        public int? Id;
    }
}