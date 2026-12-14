using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Oqtane.Database.SqlServer;
using Oqtane.Extensions;
using Oqtane.Modules;

namespace InterMail.Module.WismoReport.Repository
{
    public interface IWismoReportRepository
    {
        IEnumerable<Shared.Models.WismoReport> GetWismoReports(int ModuleId);
        IEnumerable<Shared.Models.WismoReport> GetWismoReports(int ModuleId, string sourceEnvironment);
        IEnumerable<Shared.Models.WismoReport> GetWismoReportsByPeriod(int ModuleId, string billingPeriod, string sourceEnvironment);
        Shared.Models.WismoReport GetWismoReport(int WismoReportId);
        Shared.Models.WismoReport GetWismoReport(int WismoReportId, bool tracking);
        Shared.Models.WismoReport AddWismoReport(Shared.Models.WismoReport WismoReport, int ModuleId);
        Shared.Models.WismoReport UpdateWismoReport(Shared.Models.WismoReport WismoReport);
        void DeleteWismoReport(int WismoReportId);
        List<Shared.Models.WismoReport> GenerateWismoReports(int moduleId, string billingPeriod, int[] sourceModuleIds, string sourceEnvironment);
    }

    public class WismoReportRepository : IWismoReportRepository, ITransientService
    {
        private readonly IDbContextFactory<WismoReportContext> _factory;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public WismoReportRepository(
            IDbContextFactory<WismoReportContext> factory,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _factory = factory;
            _configuration = configuration;
            _environment = environment;
        }

        public IEnumerable<Shared.Models.WismoReport> GetWismoReports(int ModuleId)
        {
            using var db = _factory.CreateDbContext();
            return db.WismoReport.Where(item => item.ModuleId == ModuleId).ToList();
        }

        public IEnumerable<Shared.Models.WismoReport> GetWismoReports(int ModuleId, string sourceEnvironment)
        {
            using var db = _factory.CreateDbContext();
            var reports = db.WismoReport.Where(item => item.ModuleId == ModuleId);
            if (WismoReportSources.IsDevelopment(_environment))
            {
                reports = reports.Where(item => item.SourceEnvironment == sourceEnvironment);
            }
            return reports.ToList();
        }

        public IEnumerable<Shared.Models.WismoReport> GetWismoReportsByPeriod(int ModuleId, string billingPeriod, string sourceEnvironment)
        {
            if (!DateTime.TryParseExact($"{billingPeriod}-01", "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var start))
            {
                return Enumerable.Empty<Shared.Models.WismoReport>();
            }

            var end = start.AddMonths(1);
            using var db = _factory.CreateDbContext();
            var reports = db.WismoReport
                .Where(item => item.ModuleId == ModuleId && item.ProductionDate.HasValue &&
                    item.ProductionDate.Value >= start && item.ProductionDate.Value < end);
            if (WismoReportSources.IsDevelopment(_environment))
            {
                reports = reports.Where(item => item.SourceEnvironment == sourceEnvironment);
            }
            return reports.ToList();
        }

        public List<Shared.Models.WismoReport> GenerateWismoReports(int moduleId, string billingPeriod, int[] sourceModuleIds, string sourceEnvironment)
        {
            if (!DateTime.TryParseExact($"{billingPeriod}-01", "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var start) || start.Year == 9999 && start.Month == 12)
            {
                throw new ArgumentException("Invalid billing period. Expected yyyy-MM.", nameof(billingPeriod));
            }

            var end = start.AddMonths(1);
            using var db = _factory.CreateDbContext();
            using var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
            var existingQuery = db.WismoReport.Where(report => report.ModuleId == moduleId &&
                report.ProductionDate >= start && report.ProductionDate < end);
            if (WismoReportSources.IsDevelopment(_environment))
            {
                existingQuery = existingQuery.Where(report => report.SourceEnvironment == sourceEnvironment);
            }
            var existing = existingQuery.ToList();
            if (existing.Count > 0)
            {
                transaction.Commit();
                return existing;
            }

            List<WismoReportSourceJob> jobs;
            if (sourceEnvironment == WismoReportSources.Dev || !WismoReportSources.IsDevelopment(_environment))
            {
                jobs = db.Set<WismoReportSourceJob>().AsNoTracking()
                    .Where(job => sourceModuleIds.Contains(job.ModuleId) &&
                        job.ProductionDate >= start && job.ProductionDate < end).ToList();
            }
            else
            {
                var connectionStringKey = WismoReportSources.GetConnectionStringKey(sourceEnvironment);
                var connectionString = _configuration.GetConnectionString(connectionStringKey);
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException($"The configured Wismo source '{sourceEnvironment}' is unavailable.");
                }

                var sourceDatabase = new SqlServerDatabase();
                using var sourceDb = new WismoJobsSourceContext(connectionString, sourceDatabase);
                jobs = sourceDb.Set<WismoReportSourceJob>().AsNoTracking()
                    .Where(job => job.ProductionDate >= start && job.ProductionDate < end).ToList();
            }
            if (jobs.Count == 0)
            {
                transaction.Commit();
                return new List<Shared.Models.WismoReport>();
            }
            if (jobs.Any(job => string.IsNullOrWhiteSpace(job.CampaignId) || string.IsNullOrWhiteSpace(job.Brand)))
            {
                throw new IncompleteWismoReportDataException();
            }

            var reports = jobs.GroupBy(job => new { job.Brand, job.CampaignId })
                .Select(group => new Shared.Models.WismoReport
                {
                    ModuleId = moduleId,
                    SourceEnvironment = sourceEnvironment,
                    Brand = group.Key.Brand,
                    CampaignName = group.Key.CampaignId,
                    ProductionDate = group.Min(job => job.ProductionDate),
                    BillingPeriod = billingPeriod,
                    JobCount = group.Count(),
                    PrintCount = group.Sum(job => job.RecipientCount),
                    Status = 0
                }).ToList();
            db.WismoReport.AddRange(reports);
            db.SaveChanges();
            transaction.Commit();
            return reports;
        }

        public Shared.Models.WismoReport GetWismoReport(int WismoReportId)
        {
            return GetWismoReport(WismoReportId, true);
        }

        public Shared.Models.WismoReport GetWismoReport(int WismoReportId, bool tracking)
        {
            using var db = _factory.CreateDbContext();
            if (tracking)
            {
                return db.WismoReport.Find(WismoReportId);
            }
            else
            {
                return db.WismoReport.AsNoTracking().FirstOrDefault(item => item.id == WismoReportId);
            }
        }

        public Shared.Models.WismoReport AddWismoReport(Shared.Models.WismoReport WismoReport, int ModuleId)
        {
            using var db = _factory.CreateDbContext();
            db.WismoReport.Add(WismoReport);
            db.SaveChanges();
            return WismoReport;
        }

        public Shared.Models.WismoReport UpdateWismoReport(Shared.Models.WismoReport WismoReport)
        {
            using var db = _factory.CreateDbContext();
            db.Entry(WismoReport).State = EntityState.Modified;
            db.SaveChanges();
            return WismoReport;
        }

        public void DeleteWismoReport(int WismoReportId)
        {
            using var db = _factory.CreateDbContext();
            var report = db.WismoReport.Find(WismoReportId);
            if (report != null)
            {
                db.WismoReport.Remove(report);
                db.SaveChanges();
            }
        }
    }
}
