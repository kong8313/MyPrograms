using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Models
{
    public class GlobalSearchResultsDto
    {
        public IList<GlobalSearchResultDto> Surveys { get; set; } = new List<GlobalSearchResultDto>();
        public IList<GlobalSearchResultDto> Interviewers { get; set; } = new List<GlobalSearchResultDto>();
        public IList<GlobalSearchResultDto> InterviewerGroups { get; set; } = new List<GlobalSearchResultDto>();
        public IList<GlobalSearchResultDto> SchedulingScripts { get; set; } = new List<GlobalSearchResultDto>();
        public IList<GlobalSearchResultDto> ExtendedStatusGroups { get; set; } = new List<GlobalSearchResultDto>();
    }

    public class GlobalSearchResultDto
    {
        public string Id { get; set; }
        public int InternalId { get; set; }
        public string Name { get; set; }
    }
}