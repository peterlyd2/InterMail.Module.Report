using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Oqtane.Services;
using Oqtane.Shared;

namespace InterMail.Module.WismoReport.Shared.Models
{
    public interface IWismoReportService
    {
        Task<List<Models.WismoReport>> GetWismoReportsAsync(int ModuleId);
        Task<List<Models.WismoReport>> GetWismoReportsByPeriodAsync(int ModuleId, string billingPeriod);
        Task<Models.WismoReport> GetWismoReportAsync(int WismoReportId, int ModuleId);
        Task<Models.WismoReport> AddWismoReportAsync(Models.WismoReport WismoReport, int ModuleId);
        Task<Models.WismoReport> UpdateWismoReportAsync(Models.WismoReport WismoReport);
        Task DeleteWismoReportAsync(int WismoReportId, int ModuleId);
        Task<WismoReportGenerationResult> GenerateWismoReportsAsync(int moduleId, string billingPeriod);
    }

    public class WismoReportService : ServiceBase, IWismoReportService
    {
        public WismoReportService(HttpClient http, SiteState siteState) : base(http, siteState) { }

        private string Apiurl => CreateApiUrl("WismoReport");

        public async Task<List<Models.WismoReport>> GetWismoReportsAsync(int ModuleId)
        {
            var reports = await GetJsonAsync<List<Models.WismoReport>>(
                CreateAuthorizationPolicyUrl($"{Apiurl}?moduleid={ModuleId}", EntityNames.Module, ModuleId),
                Enumerable.Empty<Models.WismoReport>().ToList());
            return reports.OrderByDescending(item => item.ProductionDate).ToList();
        }

        public async Task<List<Models.WismoReport>> GetWismoReportsByPeriodAsync(int ModuleId, string billingPeriod)
        {
            var reports = await GetJsonAsync<List<Models.WismoReport>>(
                CreateAuthorizationPolicyUrl($"{Apiurl}?moduleid={ModuleId}&billingperiod={billingPeriod}", EntityNames.Module, ModuleId),
                Enumerable.Empty<Models.WismoReport>().ToList());
            return reports.OrderBy(item => item.Brand).ThenByDescending(item => item.ProductionDate).ToList();
        }

        public async Task<WismoReportGenerationResult> GenerateWismoReportsAsync(int moduleId, string billingPeriod)
        {
            return await PostJsonAsync<string, WismoReportGenerationResult>(
                CreateAuthorizationPolicyUrl($"{Apiurl}/generate/{moduleId}", EntityNames.Module, moduleId), billingPeriod);
        }

        public async Task<Models.WismoReport> GetWismoReportAsync(int WismoReportId, int ModuleId)
        {
            return await GetJsonAsync<Models.WismoReport>(
                CreateAuthorizationPolicyUrl($"{Apiurl}/{WismoReportId}/{ModuleId}", EntityNames.Module, ModuleId));
        }

        public async Task<Models.WismoReport> AddWismoReportAsync(Models.WismoReport WismoReport, int ModuleId)
        {
            return await PostJsonAsync<Models.WismoReport>(
                CreateAuthorizationPolicyUrl($"{Apiurl}", EntityNames.Module, WismoReport.ModuleId), WismoReport);
        }

        public async Task<Models.WismoReport> UpdateWismoReportAsync(Models.WismoReport WismoReport)
        {
            return await PutJsonAsync<Models.WismoReport>(
                CreateAuthorizationPolicyUrl($"{Apiurl}/{WismoReport.id}", EntityNames.Module, WismoReport.ModuleId), WismoReport);
        }

        public async Task DeleteWismoReportAsync(int WismoReportId, int ModuleId)
        {
            await DeleteAsync(
                CreateAuthorizationPolicyUrl($"{Apiurl}/{WismoReportId}/{ModuleId}", EntityNames.Module, ModuleId));
        }
    }
}
