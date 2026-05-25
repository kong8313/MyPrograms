namespace Confirmit.CatiSupervisor.Api.Infrastructure.Authorization
{
    public static class AuthorizePolicies
    {
        public const string AccessCatiSupervisorPolicy = nameof(AccessCatiSupervisorPolicy);
        public const string AccessInterviewersPolicy = nameof(AccessInterviewersPolicy);
        public const string AccessResourcesPolicy = nameof(AccessResourcesPolicy);
        public const string AccessReportsPolicy = nameof(AccessReportsPolicy);
        public const string AccessSurveysPolicy = nameof(AccessSurveysPolicy);
        public const string AccessSchedulingScriptPolicy = nameof(AccessSchedulingScriptPolicy);
        public const string AccessCatiAdministratePolicy = nameof(AccessCatiAdministratePolicy);
        public const string SystemAdministratePolicy = nameof(SystemAdministratePolicy);
        public const string CheckProjectPermissionPolicy = nameof(CheckProjectPermissionPolicy);
        public const string ReadProjectPolicy = nameof(ReadProjectPolicy);
        public const string AccessDialersPolicy = nameof(AccessDialersPolicy);
        public const string AccessTransferPolicy = nameof(AccessTransferPolicy);
        public const string AccessGroupsPolicy = nameof(AccessGroupsPolicy);
        public const string TrustedSubsystemPolicy = nameof(TrustedSubsystemPolicy);
        public const string AccessAudioMonitoringPolicy = nameof(AccessAudioMonitoringPolicy);
        public const string AccessRecordedPolicy = nameof(AccessRecordedPolicy);
        public const string AccessSettingsPolicy = nameof(AccessSettingsPolicy);
    }
}