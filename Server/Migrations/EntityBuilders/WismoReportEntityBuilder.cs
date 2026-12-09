using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using Oqtane.Migrations.EntityBuilders;

namespace InterMail.Module.WismoReport.Migrations.EntityBuilders
{
    public class WismoReportEntityBuilder : AuditableBaseEntityBuilder<WismoReportEntityBuilder>
    {
        private const string _entityTableName = "WismoReport";
        private readonly PrimaryKey<WismoReportEntityBuilder> _primaryKey = new("PK_InterMailWismoReport", x => x.WismoReportId);
        private readonly ForeignKey<WismoReportEntityBuilder> _moduleForeignKey = new("FK_InterMailWismoReport_Module", x => x.ModuleId, "Module", "ModuleId", ReferentialAction.Cascade);

        public WismoReportEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            ForeignKeys.Add(_moduleForeignKey);
        }

        protected override WismoReportEntityBuilder BuildTable(ColumnsBuilder table)
        {
            WismoReportId = AddAutoIncrementColumn(table, "WismoReportId");
            ModuleId = AddIntegerColumn(table, "ModuleId");
            Brand = AddMaxStringColumn(table, "Brand");
            CampaignName = AddMaxStringColumn(table, "CampaignName");
            ProductionDate = AddDateTimeColumn(table, "ProductionDate", true);
            BillingPeriod = AddStringColumn(table, "BillingPeriod", 10, true);
            JobCount = AddIntegerColumn(table, "JobCount", true);
            PrintCount = AddIntegerColumn(table, "PrintCount", true);
            Status = AddIntegerColumn(table, "Status", true);
            Description = AddMaxStringColumn(table, "Description", true);
            AddAuditableColumns(table);
            return this;
        }

        public OperationBuilder<AddColumnOperation> WismoReportId { get; set; }
        public OperationBuilder<AddColumnOperation> ModuleId { get; set; }
        public OperationBuilder<AddColumnOperation> Brand { get; set; }
        public OperationBuilder<AddColumnOperation> CampaignName { get; set; }
        public OperationBuilder<AddColumnOperation> ProductionDate { get; set; }
        public OperationBuilder<AddColumnOperation> BillingPeriod { get; set; }
        public OperationBuilder<AddColumnOperation> JobCount { get; set; }
        public OperationBuilder<AddColumnOperation> PrintCount { get; set; }
        public OperationBuilder<AddColumnOperation> Status { get; set; }
        public OperationBuilder<AddColumnOperation> Description { get; set; }
    }
}
