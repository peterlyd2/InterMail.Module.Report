using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Oqtane.Modules;
using Oqtane.Models;
using Oqtane.Infrastructure;
using Oqtane.Interfaces;
using Oqtane.Enums;
using Oqtane.Repository;
using InterMail.Module.WismoReport.Repository;
using System.Threading.Tasks;

namespace InterMail.Module.WismoReport.Manager
{
    public class WismoReportManager : MigratableModuleBase, IInstallable, IPortable, ISearchable
    {
        private readonly IWismoReportRepository _WismoReportRepository;
        private readonly IDBContextDependencies _DBContextDependencies;

        public WismoReportManager(IWismoReportRepository WismoReportRepository, IDBContextDependencies DBContextDependencies)
        {
            _WismoReportRepository = WismoReportRepository;
            _DBContextDependencies = DBContextDependencies;
        }

        public bool Install(Tenant tenant, string version)
        {
            return Migrate(new WismoReportContext(_DBContextDependencies), tenant, MigrationType.Up);
        }

        public bool Uninstall(Tenant tenant)
        {
            return Migrate(new WismoReportContext(_DBContextDependencies), tenant, MigrationType.Down);
        }

        public string ExportModule(Oqtane.Models.Module module)
        {
            string content = "";
            var reports = _WismoReportRepository.GetWismoReports(module.ModuleId).ToList();
            if (reports != null)
            {
                content = JsonSerializer.Serialize(reports);
            }
            return content;
        }

        public void ImportModule(Oqtane.Models.Module module, string content, string version)
        {
            List<Shared.Models.WismoReport> reports = null;
            if (!string.IsNullOrEmpty(content))
            {
                reports = JsonSerializer.Deserialize<List<Shared.Models.WismoReport>>(content);
            }
            if (reports != null)
            {
                foreach (var report in reports)
                {
                    _WismoReportRepository.AddWismoReport(new Shared.Models.WismoReport
                    {
                        ModuleId = module.ModuleId,
                        SourceEnvironment = report.SourceEnvironment,
                        Brand = report.Brand,
                        CampaignName = report.CampaignName,
                        ProductionDate = report.ProductionDate,
                        BillingPeriod = report.BillingPeriod,
                        JobCount = report.JobCount,
                        PrintCount = report.PrintCount,
                        Status = report.Status,
                        Description = report.Description
                    }, module.ModuleId);
                }
            }
        }

        public Task<List<SearchContent>> GetSearchContentsAsync(PageModule pageModule, DateTime lastIndexedOn)
        {
            var searchContentList = new List<SearchContent>();

            foreach (var report in _WismoReportRepository.GetWismoReports(pageModule.ModuleId))
            {
                if (report.ModifiedOn >= lastIndexedOn)
                {
                    searchContentList.Add(new SearchContent
                    {
                        EntityName = "InterMailWismoReport",
                        EntityId = report.id.ToString(),
                        Title = $"{report.Brand} – {report.CampaignName}",
                        Body = $"{report.Brand} {report.CampaignName} {report.BillingPeriod} {report.Description}",
                        ContentModifiedBy = report.ModifiedBy,
                        ContentModifiedOn = report.ModifiedOn
                    });
                }
            }

            return Task.FromResult(searchContentList);
        }
    }
}
