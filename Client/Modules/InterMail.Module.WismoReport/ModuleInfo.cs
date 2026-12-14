using Oqtane.Models;
using Oqtane.Modules;

namespace InterMail.Module.WismoReport
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "Wismo Report",
            Description = "Campaign production billing report – grouped by brand with configurable billing-period window",
            Version = "1.0.3",
            ServerManagerType = "InterMail.Module.WismoReport.Manager.WismoReportManager, InterMail.Module.WismoReport.Server.Oqtane",
            ReleaseVersions = "1.0.0,1.0.1,1.0.2,1.0.3",
            Dependencies = "InterMail.Module.WismoReport.Shared.Oqtane",
            PackageName = "InterMail.Module.WismoReport"
        };
    }
}
