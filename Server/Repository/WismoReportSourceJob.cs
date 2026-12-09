using System;

namespace InterMail.Module.WismoReport.Repository
{
    public class WismoReportSourceJob
    {
        public int ModuleId { get; set; }
        public string CampaignId { get; set; }
        public string Brand { get; set; }
        public DateTime ProductionDate { get; set; }
        public int RecipientCount { get; set; }
    }
}
