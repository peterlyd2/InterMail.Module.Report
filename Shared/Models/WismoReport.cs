using Oqtane.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InterMail.Module.WismoReport.Shared.Models
{
    [Table("WismoReport")]
    public class WismoReport : ModelBase
    {
        public WismoReport() { }

        [Key]
        [Column("WismoReportId")]
        public int id { get; set; }
        public int ModuleId { get; set; }
        [MaxLength(20)]
        public string SourceEnvironment { get; set; } = "Dev";
        public string Brand { get; set; }
        public string CampaignName { get; set; }
        public DateTime? ProductionDate { get; set; }
        public string BillingPeriod { get; set; }
        public int? JobCount { get; set; }
        public int? PrintCount { get; set; }
        public int? Status { get; set; }
        public string Description { get; set; }
    }
}
