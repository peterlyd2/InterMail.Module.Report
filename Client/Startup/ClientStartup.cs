using InterMail.Module.WismoReport.Shared.Models;
using Microsoft.Extensions.DependencyInjection;
using Oqtane.Services;
using Telerik.Blazor.Services;
using System.Linq;

namespace InterMail.Module.WismoReport.Startup
{
    public class ClientStartup : IClientStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            if (!services.Any(s => s.ServiceType == typeof(IWismoReportService)))
            {
                services.AddScoped<IWismoReportService, WismoReportService>();
            }
            services.AddTelerikBlazor();
        }
    }
}
