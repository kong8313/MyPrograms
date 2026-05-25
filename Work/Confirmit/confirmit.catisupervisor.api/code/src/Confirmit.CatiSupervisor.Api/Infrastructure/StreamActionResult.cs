using Confirmit.NetCore.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public class StreamActionResult : ActionResult, IStatusCodeActionResult
    {
        private readonly IAsyncEnumerable<string> _data;
        public int? StatusCode { get; }
        public StreamActionResult(IAsyncEnumerable<string> data)
        {
            _data = data;
            StatusCode = (int)HttpStatusCode.OK;
        }

        public override async Task ExecuteResultAsync(ActionContext context)
        {

            await foreach (var data in _data)
                await context.HttpContext.Response.WriteAsync(data + Environment.NewLine);
        }

        public virtual void OnFormatting(ActionContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            if (StatusCode.HasValue)
            {
                context.HttpContext.Response.StatusCode = StatusCode.Value;
            }
        }
    }

}
