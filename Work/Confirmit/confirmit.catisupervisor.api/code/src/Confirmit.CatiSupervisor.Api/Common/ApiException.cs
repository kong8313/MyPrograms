using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Common
{
    public class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }
        public ProblemDetails ProblemDetails { get; }

        public ApiException(HttpStatusCode statusCode, ProblemDetails problemDetails)
        {
            StatusCode = statusCode;
            ProblemDetails = problemDetails;
        }

        public ApiException(HttpStatusCode statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }

        public dynamic ToObjectResult()
        {
            if (ProblemDetails != null)
            {
                return ProblemDetails;
            }

            return Message;
        }
    }
}
