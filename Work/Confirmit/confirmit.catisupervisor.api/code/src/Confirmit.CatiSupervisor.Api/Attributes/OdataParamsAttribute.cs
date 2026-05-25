using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Attributes
{
    public class ODataParamsAttribute : ActionFilterAttribute
    {
        public int MaxTop { get; set; }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.Request.Query.ContainsKey("$top"))
            {
                var top = context.HttpContext.Request.Query["$top"];
                if (int.Parse(top) > MaxTop)
                {
                    context.Result = new BadRequestObjectResult($"$top parameter should not be greater than {MaxTop}");
                }
            }
            else
            {
                var queryitems = context.HttpContext.Request.Query.ToArray();
                var newQuery = new QueryBuilder(queryitems);
                newQuery.Add("$top", MaxTop.ToString());
                context.HttpContext.Request.QueryString = newQuery.ToQueryString();
            }
        }
    }
}