using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Oqtane.Modules;
using Oqtane.Repository;
using Oqtane.Infrastructure;
using Oqtane.Repository.Databases.Interfaces;

namespace InterMail.Module.WismoReport.Repository
{
    public class WismoReportContext : DBContextBase, ITransientService, IMultiDatabase
    {
        public virtual DbSet<Shared.Models.WismoReport> WismoReport { get; set; }

        public WismoReportContext(IDBContextDependencies DBContextDependencies) : base(DBContextDependencies)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Shared.Models.WismoReport>().ToTable(ActiveDatabase.RewriteName("WismoReport"));
            builder.Entity<WismoReportSourceJob>().HasNoKey()
                .ToTable(ActiveDatabase.RewriteName("WismoJobs"), table => table.ExcludeFromMigrations());
        }
    }
}
