using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace Confirmit.CatiInterviewer.Api.Authorization
{
    public class AuthorizedInterviewerRequirementHandler : AuthorizationHandler<AuthorizedInterviewerRequirement>
    {
        private readonly JwtTokenService _jwtTokenService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public const string InterviewerTokenHeaderName = "X-Confirmit-InterviewerToken";

        public AuthorizedInterviewerRequirementHandler(JwtTokenService jwtTokenService, IHttpContextAccessor httpContextAccessor)
        {
            _jwtTokenService = jwtTokenService;
            _httpContextAccessor = httpContextAccessor;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AuthorizedInterviewerRequirement requirement)
        {
            try
            {
                if (_httpContextAccessor.HttpContext.Request.Headers.TryGetValue(InterviewerTokenHeaderName, out var values))
                {
                    var token = values.FirstOrDefault();
                    var claims = _jwtTokenService.ValidateJwtToken(token).Identities.ToList();
                    var claimTypes = claims.SelectMany(x => x.Claims).Select(x => x.Type).ToList();
                    if (claimTypes.Contains(AuthService.CompanyIdClaimType) && claimTypes.Contains(AuthService.PersonIdClaimType))
                    {
                        context.User.AddIdentities(claims);
                        context.Succeed(requirement);
                    }
                }

                return Task.FromResult(0);
            }
            catch
            {
                return Task.FromResult(0);
            }
        }
    }
}