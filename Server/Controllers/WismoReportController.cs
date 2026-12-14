using InterMail.Module.WismoReport.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Oqtane.Controllers;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Oqtane.Shared;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace InterMail.Module.WismoReport.Controllers
{
    [Route(ControllerRoutes.ApiRoute)]
    public class WismoReportController : ModuleControllerBase
    {
        private readonly IWismoReportService _WismoReportService;

        public WismoReportController(
            IWismoReportService WismoReportService,
            ILogManager logger,
            IHttpContextAccessor accessor) : base(logger, accessor)
        {
            _WismoReportService = WismoReportService;
        }

        // GET: api/<controller>?moduleid=x
        // GET: api/<controller>?moduleid=x&billingperiod=2025-03
        [HttpGet]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<IEnumerable<Shared.Models.WismoReport>> Get(
            string moduleid,
            [FromQuery] string billingperiod = null,
            [FromQuery] string sourceEnvironment = null)
        {
            if (int.TryParse(moduleid, out int ModuleId) && IsAuthorizedEntityId(EntityNames.Module, ModuleId))
            {
                if (!string.IsNullOrWhiteSpace(billingperiod))
                {
                    return await _WismoReportService.GetWismoReportsByPeriodAsync(ModuleId, billingperiod, sourceEnvironment);
                }
                return await _WismoReportService.GetWismoReportsAsync(ModuleId, sourceEnvironment);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Get Attempt {ModuleId}", moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return null;
            }
        }

        [HttpGet("sources")]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<IEnumerable<string>> GetSources(string moduleid)
        {
            if (int.TryParse(moduleid, out int ModuleId) && IsAuthorizedEntityId(EntityNames.Module, ModuleId))
            {
                return await _WismoReportService.GetSourceEnvironmentsAsync(ModuleId);
            }

            HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
            return null;
        }

        // GET api/<controller>/5/1
        [HttpGet("{id}/{moduleid}")]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<Shared.Models.WismoReport> Get(int id, int moduleid)
        {
            var report = await _WismoReportService.GetWismoReportAsync(id, moduleid);
            if (report != null && IsAuthorizedEntityId(EntityNames.Module, report.ModuleId))
            {
                return report;
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Get Attempt {WismoReportId} {ModuleId}", id, moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return null;
            }
        }

        // POST api/<controller>
        [HttpPost]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<Shared.Models.WismoReport> Post([FromBody] Shared.Models.WismoReport WismoReport)
        {
            if (ModelState.IsValid && IsAuthorizedEntityId(EntityNames.Module, WismoReport.ModuleId))
            {
                WismoReport = await _WismoReportService.AddWismoReportAsync(WismoReport, WismoReport.ModuleId);
                _logger.Log(LogLevel.Information, this, LogFunction.Create, "WismoReport Added {WismoReport}", WismoReport);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Post Attempt {WismoReport}", WismoReport);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                WismoReport = null;
            }
            return WismoReport;
        }

        [HttpPost("generate/{moduleid}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<ActionResult<WismoReportGenerationResult>> Generate(
            int moduleid,
            [FromBody] string billingPeriod,
            [FromQuery] string sourceEnvironment = null)
        {
            if (!ModelState.IsValid || !IsAuthorizedEntityId(EntityNames.Module, moduleid))
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Generate Attempt {ModuleId}", moduleid);
                return Forbid();
            }

            try
            {
                return await _WismoReportService.GenerateWismoReportsAsync(moduleid, billingPeriod, sourceEnvironment);
            }
            catch (System.ArgumentException ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Create, "Invalid WismoReport generation request {ModuleId} {Error}", moduleid, ex.Message);
                return BadRequest(ex.Message);
            }
            catch (System.InvalidOperationException ex)
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Create, "WismoReport generation failed {ModuleId} {Error}", moduleid, ex.Message);
                return BadRequest(ex.Message);
            }
            catch (System.UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // PUT api/<controller>/5
        [HttpPut("{id}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<Shared.Models.WismoReport> Put(int id, [FromBody] Shared.Models.WismoReport WismoReport)
        {
            if (ModelState.IsValid && WismoReport.id == id && IsAuthorizedEntityId(EntityNames.Module, WismoReport.ModuleId))
            {
                WismoReport = await _WismoReportService.UpdateWismoReportAsync(WismoReport);
                _logger.Log(LogLevel.Information, this, LogFunction.Update, "WismoReport Updated {WismoReport}", WismoReport);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Put Attempt {WismoReport}", WismoReport);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                WismoReport = null;
            }
            return WismoReport;
        }

        // DELETE api/<controller>/5/1
        [HttpDelete("{id}/{moduleid}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task Delete(int id, int moduleid)
        {
            if (IsAuthorizedEntityId(EntityNames.Module, moduleid))
            {
                await _WismoReportService.DeleteWismoReportAsync(id, moduleid);
                _logger.Log(LogLevel.Information, this, LogFunction.Delete, "WismoReport Deleted {WismoReportId}", id);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Delete Attempt {WismoReportId} {ModuleId}", id, moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
            }
        }
    }
}
