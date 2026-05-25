using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.Authorization
{
    public class AuthorizeAnyPolicyFilter : IAsyncAuthorizationFilter
    {
        private readonly IAuthorizationService _authorization;
        public string[] Policies { get; }

        /// <summary>
        /// Initializes a new instance of the AuthorizeAnyPolicyFilter class.
        /// </summary>
        /// <param name="policies">A comma delimited list of policies that are allowed to access the resource.</param>
        /// <param name="authorization">The AuthorizationFilterContext.</param>
        public AuthorizeAnyPolicyFilter(string[] policies, IAuthorizationService authorization)
        {
            Policies = policies;
            _authorization = authorization;
        }

        /// <summary>
        /// Called early in the filter pipeline to confirm request is authorized.
        /// </summary>
        /// <param name="context">A context for _authorization filters i.e. IAuthorizationFilter and IAsyncAuthorizationFilter implementations.</param>
        /// <returns>Sets the context.Result to ForbidResult() if the user fails all of the policies listed.</returns>
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            // Loop through policies.  User need only belong to one policy to be authorized.
            foreach (var policy in Policies)
            {
                var authorized = await _authorization.AuthorizeAsync(context.HttpContext.User, policy.Trim());
                if (authorized.Succeeded)
                {
                    return;
                }
            }

            context.Result = new ForbidResult();
        }
    }
}