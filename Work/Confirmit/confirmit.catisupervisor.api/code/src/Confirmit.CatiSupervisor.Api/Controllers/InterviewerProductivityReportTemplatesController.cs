using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessReportsPolicy)]
    [Route("interviewerproductivityreport")]
    public class InterviewerProductivityReportTemplatesController : ControllerBase
    {
        private readonly IProductivityReportTemplateService _productivityReportTemplateService;

        public InterviewerProductivityReportTemplatesController(IProductivityReportTemplateService productivityReportTemplateService)
        {
            _productivityReportTemplateService = productivityReportTemplateService;
        }

        //return all existing templates
        [HttpGet("templates")]
        public async Task<IEnumerable<InterviewerProductivityReportTemplate>> GetTemplatesList()
        {
            return await _productivityReportTemplateService.GetTemplatesListForCurrentUser();
        }

        //return template with {id}
        [HttpGet("templates/{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<InterviewerProductivityReportTemplate>> GetTemplate(int id)
        {
            var resultKeyValuePair = await _productivityReportTemplateService.GetTemplate(id);

            switch (resultKeyValuePair.Key)
            {
                case InterviewerProductivityReportTemplateServiceCommandResult.NotFound:
                    return NotFound();
                case InterviewerProductivityReportTemplateServiceCommandResult.Forbidden:
                    return Forbid();
                case InterviewerProductivityReportTemplateServiceCommandResult.Success:
                    return Ok(resultKeyValuePair.Value);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        //update template with {id}
        [HttpPut("templates/{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateTemplate(int id, [FromBody] InterviewerProductivityReportTemplate template)
        {
            if (id != template.Id)
            {
                return BadRequest();
            }

            var result = await _productivityReportTemplateService.UpdateTemplate(template);

            switch (result)
            {
                case InterviewerProductivityReportTemplateServiceCommandResult.Forbidden:
                    return Forbid();
                case InterviewerProductivityReportTemplateServiceCommandResult.NotFound:
                    return NotFound();
                case InterviewerProductivityReportTemplateServiceCommandResult.Success:
                    return NoContent();
                case InterviewerProductivityReportTemplateServiceCommandResult.Conflict:
                    return BadRequest(FailedRequestReasons.NameExistsWhenTryingToCreateTemplate);
                default:
                    return NoContent();
            }
        }

        //delete template with {id}
        [HttpDelete("templates/{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteTemplate(int id)
        {
            var result = await _productivityReportTemplateService.DeleteTemplate(id);

            switch (result)
            {
                case InterviewerProductivityReportTemplateServiceCommandResult.NotFound:
                    return NotFound();
                case InterviewerProductivityReportTemplateServiceCommandResult.Forbidden:
                    return Forbid();
                case InterviewerProductivityReportTemplateServiceCommandResult.Locked:
                    return BadRequest(FailedRequestReasons.CurrentTemplateIsSetForScheduledReport);
                case InterviewerProductivityReportTemplateServiceCommandResult.Success:
                    return NoContent();
                default:
                    return NoContent();
            }
        }

        //create new template 
        [HttpPost("templates")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateNewTemplate([FromBody]InterviewerProductivityReportTemplate template)
        {
            var (result, newTemplate) = await _productivityReportTemplateService.CreateTemplate(template);

            if (result == InterviewerProductivityReportTemplateServiceCommandResult.Conflict)
            {
                return BadRequest(FailedRequestReasons.NameExistsWhenTryingToCreateTemplate);
            }

            return CreatedAtAction(nameof(GetTemplate), new { id = newTemplate.Id }, newTemplate);
        }

        //set template with {id} as default
        [HttpPut("templates/{id}/default")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> SetTemplateAsDefault(int id)
        {
            var result = await _productivityReportTemplateService.SetTemplateAsDefault(id);
            switch (result)
            {
                case InterviewerProductivityReportTemplateServiceCommandResult.NotFound:
                    return NotFound();
                case InterviewerProductivityReportTemplateServiceCommandResult.Forbidden:
                    return Forbid();
                case InterviewerProductivityReportTemplateServiceCommandResult.Success:
                    return NoContent();
                default:
                    return NoContent();
            }
        }
    }
}
