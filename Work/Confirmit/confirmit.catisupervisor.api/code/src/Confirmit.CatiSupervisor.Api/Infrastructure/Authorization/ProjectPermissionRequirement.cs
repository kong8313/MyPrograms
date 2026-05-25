using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.Authorization
{
    public class CheckProjectPermissionRequirement : IAuthorizationRequirement
    {
        public bool SuperviseCati { get; set; }
        public AccessLevel SurveyAccessLevel { get; set; }
    }

    public class CheckProjectPermissionHandler : AuthorizationHandler<CheckProjectPermissionRequirement>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ISurveyPermissionManager _surveyPermissionManager;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly SurveysQueries _surveysQueries;

        public CheckProjectPermissionHandler(IHttpContextAccessor httpContextAccessor,
            ISurveyPermissionManager surveyPermissionManager,
            IUserInfoProvider userInfoProvider,
            SurveysQueries surveysQueries)
        {
            _httpContextAccessor = httpContextAccessor;
            _surveyPermissionManager = surveyPermissionManager;
            _userInfoProvider = userInfoProvider;
            _surveysQueries = surveysQueries;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, CheckProjectPermissionRequirement requirement)
        {
            var routeData = _httpContextAccessor.HttpContext.GetRouteData();

            if (routeData.Values.TryGetValue("projectId", out var projectId))
            {
                var companyId = _userInfoProvider.CompanyId;
                var survey = await _surveysQueries.GetSurveyByProjectId(companyId, projectId.ToString());

                if (survey != null && (_userInfoProvider.HasAccessToAllSurveysInAllCompanies || _userInfoProvider.HasAccessToAllSurveysInNativeCompany && _userInfoProvider.NativeCompanyId == companyId))
                {
                    context.Succeed(requirement);
                }
                else if (await _surveyPermissionManager.CheckExplicitPermission(projectId.ToString(), requirement))
                {
                    context.Succeed(requirement);
                }
                else if (await _surveyPermissionManager.CheckProjectPermission(companyId, projectId.ToString())) //checking implicit permissions in another company
                {
                    context.Succeed(requirement);
                }
                else
                {
                    context.Fail();
                }
            }
        }
    }
}