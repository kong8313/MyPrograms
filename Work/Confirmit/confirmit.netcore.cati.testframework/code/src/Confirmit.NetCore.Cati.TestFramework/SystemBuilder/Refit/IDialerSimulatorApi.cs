using System.Threading.Tasks;
using Refit;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit
{
    public enum GeneratorBehaviorType
    {
        Manual,
        Value
    }

    public class GeneratorFilter
    {
        public int? CompanyId { get; set; }
        public int? DialerId { get; set; }
        public long? CampaignId { get; set; }
        public int? AgentId { get; set; }
        public int? InterviewId { get; set; }
    }
    public class GeneratorBehavior
    {
        public string Id { get; set; }
        public GeneratorBehaviorType Type { get; set; }
        public string Owner { get; set; }
        public string Value { get; set; }
        public GeneratorFilter Filter { get; set; }
    }

    public class ContextInfo
    {
        public long CompanyId { get; set; }
        public long DialerId { get; set; }
        public long CampaignId { get; set; }
        public int AgentId { get; set; }
        public int? InterviewId { get; set; }
    }

    public class Activity
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Owner { get; set; }
        public ContextInfo Context { get; set; }
        public string[] Commands { get; set; }
    }

    public class Generator
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public GeneratorBehavior[] Behaviors { get; set; }
    }

    public class InboundCall
    {
        public int CompanyId;
        public int DialerId;
        public string DdiNumber;
        public string CliNumber;
        public string InboudCallId;
    }

    public interface IDialerSimulatorApi
    {
        [Post("/generators/{generatorName}/behaviors")]
        Task<string> AddGeneratorBehavior([AliasAs("generatorName")] string generatorName, GeneratorBehavior behavior);

        [Delete("/generators/{generatorName}/behaviors/{behaviorId}")]
        Task DeleteGeneratorBehavior([AliasAs("generatorName")] string generatorName, [AliasAs("behaviorId")] string behaviorId);

        [Get("/activities")]
        Task<Activity[]> GetActivities();

        [Get("/generators")]
        Task<Generator[]> GetGenerators();

        [Post("/inbound/calls")]
        Task CreateInboundCall(InboundCall call);

        [Delete("/dialers")]
        Task DeleteDialer(int companyId, int dialerId);
    }
}
