using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Oqtane.Modules;

namespace InterMail.Module.WismoReport.Repository
{
    public interface IWismoReportRepository
    {
        IEnumerable<Shared.Models.WismoReport> GetWismoReports(int ModuleId);
        IEnumerable<Shared.Models.WismoReport> GetWismoReportsByPeriod(int ModuleId, string billingPeriod);
        Shared.Models.WismoReport GetWismoReport(int WismoReportId);
        Shared.Models.WismoReport GetWismoReport(int WismoReportId, bool tracking);
        Shared.Models.WismoReport AddWismoReport(Shared.Models.WismoReport WismoReport, int ModuleId);
        Shared.Models.WismoReport UpdateWismoReport(Shared.Models.WismoReport WismoReport);
        void DeleteWismoReport(int WismoReportId);
        List<Shared.Models.WismoReport> GenerateWismoReports(int moduleId, string billingPeriod, int[] sourceModuleIds);
    }

    public class WismoReportRepository : IWismoReportRepository, ITransientService
    {
        private readonly IDbContextFactory<WismoReportContext> _factory;

        public WismoReportRepository(IDbContextFactory<WismoReportContext> factory)
        {
            _factory = factory;
        }

        public IEnumerable<Shared.Models.WismoReport> GetWismoReports(int ModuleId)
        {
            using var db = _factory.CreateDbContext();
            return db.WismoReport.Where(item => item.ModuleId == ModuleId).ToList();
        }

        public IEnumerable<Shared.Models.WismoReport> GetWismoReportsByPeriod(int ModuleId, string billingPeriod)
        {
            if (!DateTime.TryParseExact($"{billingPeriod}-01", "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var start))
            {
                return Enumerable.Empty<Shared.Models.WismoReport>();
            }

            var end = start.AddMonths(1);
            using var db = _factory.CreateDbContext();
            return db.WismoReport
                .Where(item => item.ModuleId == ModuleId && item.ProductionDate.HasValue &&
                    item.ProductionDate.Value >= start && item.ProductionDate.Value < end)
                .ToList();
        }

        public List<Shared.Models.WismoReport> GenerateWismoReports(int moduleId, string billingPeriod, int[] sourceModuleIds)
        {
            if (!DateTime.TryParseExact($"{billingPeriod}-01", "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var start) || start.Year == 9999 && start.Month == 12)
            {
                throw new ArgumentException("Invalid billing period. Expected yyyy-MM.", nameof(billingPeriod));
            }

            var end = start.AddMonths(1);
            using var db = _factory.CreateDbContext();
            using var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
            var existing = db.WismoReport.Where(report => report.ModuleId == moduleId &&
                report.ProductionDate >= start && report.ProductionDate < end).ToList();
            if (existing.Count > 0)
            {
                transaction.Commit();
                return existing;
            }

            var jobs = db.Set<WismoReportSourceJob>().AsNoTracking()
                .Where(job => sourceModuleIds.Contains(job.ModuleId) &&
                    job.ProductionDate >= start && job.ProductionDate < end).ToList();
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
