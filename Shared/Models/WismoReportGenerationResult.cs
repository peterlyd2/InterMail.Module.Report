using System.Collections.Generic;

namespace InterMail.Module.WismoReport.Shared.Models
{
    public class WismoReportGenerationResult
    {
        public List<WismoReport> Reports { get; set; } = new();
        public string Message { get; set; } = string.Empty;
    }
}
