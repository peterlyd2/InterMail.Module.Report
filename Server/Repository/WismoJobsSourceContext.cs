using Microsoft.EntityFrameworkCore;
using Oqtane.Databases.Interfaces;
using Oqtane.Extensions;

namespace InterMail.Module.WismoReport.Repository
{
    internal sealed class WismoJobsSourceContext : DbContext
    {
        private readonly IDatabase _database;

        public WismoJobsSourceContext(string connectionString, IDatabase database)
            : base(CreateOptions(connectionString, database))
        {
            _database = database;
        }

        private static DbContextOptions<WismoJobsSourceContext> CreateOptions(string connectionString, IDatabase database)
        {
            var options = new DbContextOptionsBuilder<WismoJobsSourceContext>();
            options.UseOqtaneDatabase(database, connectionString);
            return options.Options;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<WismoReportSourceJob>().HasNoKey()
                .ToTable(_database.RewriteName("WismoJobs"));
        }
    }
}
