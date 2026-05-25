using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public interface IUserInfoProvider : IUserInfo
    {
        int NativeCompanyId { get; }
        string NativeCompanyName { get; }
        string Email { get; }
        string FullName { get; }
        int UserId { get; }
        bool IsCatiAdmin { get; }
        bool HasAccessToAllSurveysInAllCompanies { get; }
        bool HasAccessToAllSurveysInNativeCompany { get; }
        bool HasAccessToPiiData { get; }
        bool HasPermission(string permission);
        bool HasAnyPermission(IEnumerable<string> permissions);
    }
}