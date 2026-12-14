using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Security;
using Oqtane.Shared;
using InterMail.Module.WismoReport.Shared.Models;
using InterMail.Module.WismoReport.Repository;

namespace InterMail.Module.WismoReport.Services
{
    public class ServerWismoReportService : IWismoReportService
    {
        private readonly IWismoReportRepository _WismoReportRepository;
        private readonly IUserPermissions _userPermissions;
        private readonly ILogManager _logger;
        private readonly IHttpContextAccessor _accessor;
        private readonly Alias _alias;
        private readonly Oqtane.Repository.IModuleRepository _moduleRepository;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public ServerWismoReportService(
            IWismoReportRepository WismoReportRepository,
            IUserPermissions userPermissions,
            ITenantManager tenantManager,
            ILogManager logger,
            IHttpContextAccessor accessor,
            Oqtane.Repository.IModuleRepository moduleRepository,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _WismoReportRepository = WismoReportRepository;
            _userPermissions = userPermissions;
            _logger = logger;
            _accessor = accessor;
            _alias = tenantManager.GetAlias();
            _moduleRepository = moduleRepository;
            _configuration = configuration;
            _environment = environment;
        }

        private bool CanView(int moduleId) =>
            _userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, moduleId, PermissionNames.View);

        private bool CanEdit(int moduleId) =>
            _userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, moduleId, PermissionNames.Edit) ||
            _accessor.HttpContext.User.IsInRole(RoleNames.Admin);

        public Task<List<Shared.Models.WismoReport>> GetWismoReportsAsync(int ModuleId, string sourceEnvironment)
        {
            if (CanView(ModuleId))
            {
                var source = WismoReportSources.Resolve(sourceEnvironment, _environment, _configuration);
                return Task.FromResult(_WismoReportRepository.GetWismoReports(ModuleId, source).ToList());
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Get Attempt {ModuleId}", ModuleId);
                return null;
            }
        }

        public Task<List<string>> GetSourceEnvironmentsAsync(int moduleId)
        {
            if (CanView(moduleId))
            {
                return Task.FromResult(WismoReportSources.GetAvailable(_configuration, _environment));
            }

            _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport sources Get Attempt {ModuleId}", moduleId);
            throw new System.UnauthorizedAccessException("You do not have permission to view this report.");
        }

        public Task<List<Shared.Models.WismoReport>> GetWismoReportsByPeriodAsync(int ModuleId, string billingPeriod, string sourceEnvironment)
        {
            if (CanView(ModuleId))
            {
                var source = WismoReportSources.Resolve(sourceEnvironment, _environment, _configuration);
                return Task.FromResult(_WismoReportRepository.GetWismoReportsByPeriod(ModuleId, billingPeriod, source).ToList());
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Get Attempt {ModuleId}", ModuleId);
                return null;
            }
        }

        public Task<WismoReportGenerationResult> GenerateWismoReportsAsync(int moduleId, string billingPeriod, string sourceEnvironment)
        {
            if (!CanView(moduleId) || !CanEdit(moduleId))
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Generate Attempt {ModuleId}", moduleId);
                throw new System.UnauthorizedAccessException("You do not have permission to generate this report.");
            }

            var source = WismoReportSources.Resolve(sourceEnvironment, _environment, _configuration);
            var sourceModuleIds = _moduleRepository.GetModules(_alias.SiteId)
                .Where(module => CanView(module.ModuleId)).Select(module => module.ModuleId).ToArray();
            List<Shared.Models.WismoReport> reports;
            try
            {
                reports = _WismoReportRepository.GenerateWismoReports(moduleId, billingPeriod, sourceModuleIds, source);
            }
            catch (IncompleteWismoReportDataException ex)
            {
                _logger.Log(LogLevel.Information, this, LogFunction.Read,
                    "Incomplete production data for WismoReport {ModuleId} {BillingPeriod}: {Message}", moduleId, billingPeriod, ex.Message);
                return Task.FromResult(new WismoReportGenerationResult { Message = ex.Message });
            }

            var result = new WismoReportGenerationResult { Reports = reports };
            if (reports.Count == 0)
            {
                _logger.Log(LogLevel.Information, this, LogFunction.Read,
                    "No production data for WismoReport {ModuleId} {BillingPeriod}", moduleId, billingPeriod);
                result.Message = $"Ingen produktionsdata fundet for {InterMail.Module.WismoReport.Shared.BillingPeriodHelper.FormatPeriodLabel(billingPeriod)} i de tilgængelige kildemoduler. Der er ingen data at generere en rapport fra.";
            }
            else
            {
                _logger.Log(LogLevel.Information, this, LogFunction.Create,
                    "WismoReport generation completed {ModuleId} {BillingPeriod} {Count}", moduleId, billingPeriod, reports.Count);
            }
            return Task.FromResult(result);
        }

        public Task<Shared.Models.WismoReport> GetWismoReportAsync(int WismoReportId, int ModuleId)
        {
            if (CanView(ModuleId))
            {
                return Task.FromResult(_WismoReportRepository.GetWismoReport(WismoReportId));
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Get Attempt {WismoReportId} {ModuleId}", WismoReportId, ModuleId);
                return null;
            }
        }

        public Task<Shared.Models.WismoReport> AddWismoReportAsync(Shared.Models.WismoReport WismoReport, int ModuleId)
        {
            if (CanEdit(ModuleId))
            {
                WismoReport = _WismoReportRepository.AddWismoReport(WismoReport, ModuleId);
                _logger.Log(LogLevel.Information, this, LogFunction.Create, "WismoReport Added {WismoReport}", WismoReport);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Add Attempt {WismoReport}", WismoReport);
                WismoReport = null;
            }
            return Task.FromResult(WismoReport);
        }

        public Task<Shared.Models.WismoReport> UpdateWismoReportAsync(Shared.Models.WismoReport WismoReport)
        {
            if (CanEdit(WismoReport.ModuleId))
            {
                WismoReport = _WismoReportRepository.UpdateWismoReport(WismoReport);
                _logger.Log(LogLevel.Information, this, LogFunction.Update, "WismoReport Updated {WismoReport}", WismoReport);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Update Attempt {WismoReport}", WismoReport);
                WismoReport = null;
            }
            return Task.FromResult(WismoReport);
        }

        public Task DeleteWismoReportAsync(int WismoReportId, int ModuleId)
        {
            if (CanEdit(ModuleId))
            {
                _WismoReportRepository.DeleteWismoReport(WismoReportId);
                _logger.Log(LogLevel.Information, this, LogFunction.Delete, "WismoReport Deleted {WismoReportId}", WismoReportId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized WismoReport Delete Attempt {WismoReportId} {ModuleId}", WismoReportId, ModuleId);
            }
            return Task.CompletedTask;
        }
    }
}
