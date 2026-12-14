using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using InterMail.Module.WismoReport.Repository;

namespace InterMail.Module.WismoReport.Migrations
{
    [DbContext(typeof(WismoReportContext))]
    [Migration("InterMail.Module.WismoReport.01.00.03.00")]
    public class AddSourceEnvironment : MultiDatabaseMigration
    {
        public AddSourceEnvironment(IDatabase database) : base(database)
        {
        }

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: ActiveDatabase.RewriteName("SourceEnvironment"),
                table: ActiveDatabase.RewriteName("WismoReport"),
                maxLength: 20,
                nullable: false,
                defaultValue: "Dev");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: ActiveDatabase.RewriteName("SourceEnvironment"),
                table: ActiveDatabase.RewriteName("WismoReport"));
        }
    }
}
