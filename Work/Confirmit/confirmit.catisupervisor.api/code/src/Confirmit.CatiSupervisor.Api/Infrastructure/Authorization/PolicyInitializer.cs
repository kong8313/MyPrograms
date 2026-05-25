using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Microsoft.AspNetCore.Authorization;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.Authorization
{
    public class PolicyInitializer
    {
        static readonly List<string> AdminRoles = new List<string>
        {
            SystemPermissions.SystemProjectAdministrate,
            SystemPermissions.SystemCatiAdministrate,
            SystemPermissions.SystemAdministrate,
            SystemPermissions.SystemCatiSupervisorAdmin,
            SystemPermissions.AccountRead
        };

        public static void AddAccessCatiSupervisorPolicy(AuthorizationOptions options)
        {
            options.AddPolicy(AuthorizePolicies.AccessCatiSupervisorPolicy, policy => policy.RequireRole(
                new List<string>(AdminRoles)
                {
                    SystemPermissions.SystemCatiSuperviseSurveys,
                    SystemPermissions.SystemCatiSuperviseInterviewers,
                    SystemPermissions.SystemCatiSuperviseResources,
                    SystemPermissions.SystemCatiSuperviseScheduling,
                    SystemPermissions.SystemCatiSuperviseReports,
                    SystemPermissions.SystemCatiSuperviseActivity,
                    SystemPermissions.SystemCatiSuperviseMonitor,
                    SystemPermissions.SystemCatiSuperviseRecorded,
                    SystemPermissions.SystemCapiSupervisor
                }));
        }

        public static void AddAccessAudioMonitoringSupervisorPolicy(AuthorizationOptions options)
        {
            options.AddPolicy(AuthorizePolicies.AccessAudioMonitoringPolicy, policy => policy.RequireRole(
                new List<string>(AdminRoles)
                {
                    SystemPermissions.SystemCatiSuperviseActivity,
                    SystemPermissions.SystemCatiSuperviseMonitor,
                }));
        }

        public static void AddPolicy(AuthorizationOptions options, string name, string role)
        {
            options.AddPolicy(name, policy => policy.RequireRole(new List<string>(AdminRoles) { role }));
        }

        public static void AddPolicy(AuthorizationOptions options, string name, params IAuthorizationRequirement[] requirements)
        {
            options.AddPolicy(name, policy => policy.AddRequirements(requirements));
        }
    }
}
