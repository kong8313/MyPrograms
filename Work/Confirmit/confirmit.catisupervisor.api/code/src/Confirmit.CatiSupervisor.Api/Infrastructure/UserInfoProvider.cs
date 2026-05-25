using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.Configuration;
using Confirmit.Databases;
using Confirmit.NetCore.Identity.Api.Authentication;
using Confirmit.NetCore.Identity.Sdk.Claims;
using Confirmit.Security.Crypto;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public class UserInfoProvider : IUserInfoProvider
    {
        private const string CatiCompanyCookieName = "caticompany";

        public string UserName { get; }
        public string FullName { get; }
        public int UserId { get; }

        /// <summary>
        /// Current company id taking in account company switched via cookie 
        /// </summary>
        public int CompanyId { get; }
        public int NativeCompanyId { get; }
        public string NativeCompanyName { get; }
        public string Email { get; }
        public bool IsCatiAdmin { get; }
        public bool HasAccessToAllSurveysInAllCompanies { get; }
        public bool HasAccessToAllSurveysInNativeCompany { get; }
        public bool HasAccessToPiiData { get; }

        private const string TrustedSubsystemScope = "api.catisupervisor.read";
        private readonly HashSet<string> _userRoles;

        public UserInfoProvider(IHttpContextAccessor context, ILogger<UserInfoProvider> logger)
        {
            var httpContext = context.HttpContext;
            var companyIdFromTrustedSubsystem = -1;

            if (httpContext != null && httpContext.User.IsTrustedSubsystemAuthorized(new[] { TrustedSubsystemScope }))
            {
                if (httpContext.Request.Query.TryGetValue("companyId", out var companyIdValue) && !string.IsNullOrWhiteSpace(companyIdValue))
                {
                    companyIdFromTrustedSubsystem = int.Parse(companyIdValue);
                }
                else
                {
                    var r = new Regex(@"^\/admin\/companies\/(?<id>\d+)");
                    var m = r.Match(httpContext.Request.Path.Value);
                    if (m.Success)
                    {
                        companyIdFromTrustedSubsystem = Convert.ToInt32(m.Groups["id"].Value);
                    }
                }
            }

            var user = context.HttpContext.User;
            UserName = user.UserName();
            UserId = user.UserId();

            var catiCompanyHeader = context.HttpContext.Request.Headers[CatiCompanyCookieName];

            NativeCompanyId = user.CompanyId();
            NativeCompanyName = user.CompanyName();
            Email = user.Email();
            FullName = $"{user.FirstName()} {user.LastName()}";
            if (companyIdFromTrustedSubsystem != -1)
            {
                CompanyId = companyIdFromTrustedSubsystem;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(catiCompanyHeader))
                {
                    CompanyId = user.CompanyId();
                }
                else
                {
                    try
                    {
                        // TODO: check cookie to understand if we use switched company
                        var stringEncryption = new StringEncryption(
                            ConfirmitConfiguration.GetStringValue(
                                "Aes128Key",
                                string.Empty));
                        CompanyId = int.Parse(stringEncryption.DecryptString(catiCompanyHeader));
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex,
                            "Error has occured when trying to decrypt cookie value to detect switched company. Cookie value {cookie}",
                            catiCompanyHeader);
                        CompanyId = user.CompanyId();
                    }
                }
            }

            _userRoles = user.Claims
                .Where(c => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
                .Select(c => c.Value).ToHashSet();

            var isSystemAdmin = HasPermission(SystemPermissions.SystemAdministrate);
            var isProsUser = isSystemAdmin || HasPermission(SystemPermissions.SystemCatiSupervisorAdmin) || HasPermission(SystemPermissions.AccountRead);//now 'AccountRead' is equivalent to 'SystemCatiSupervisorAdmin' but we need to change it in future
            IsCatiAdmin = isProsUser || HasPermission(SystemPermissions.SystemCatiAdministrate);
            HasAccessToAllSurveysInAllCompanies = isSystemAdmin || HasPermission(SystemPermissions.SystemProjectAdministrate);
            HasAccessToAllSurveysInNativeCompany = IsCatiAdmin || HasAccessToAllSurveysInAllCompanies || HasPermission(SystemPermissions.SystemCatiProjectAdministrate);

            if (HasPermission(SystemPermissions.SystemCatiAdministrate) && HasPermission(SystemPermissions.SystemCatiParentAdministrate))
            {
                CompanyId = DbLib.GetParentCatiCompanyId(CompanyId);
            }

            HasAccessToPiiData = HasPermission(SystemPermissions.SystemAdministrate) || HasPermission(SystemPermissions.SystemProjectAdministrate) || HasPermission(SystemPermissions.SystemCatiSupervisorAdmin) || HasPermission(SystemPermissions.AccountRead);
        }

        public bool HasPermission(string permission) => _userRoles.Contains(permission);

        public bool HasAnyPermission(IEnumerable<string> permissions) => permissions.Any(HasPermission);
    }
}