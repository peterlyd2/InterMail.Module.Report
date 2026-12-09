using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Oqtane.Infrastructure;
using InterMail.Module.WismoReport.Repository;
using InterMail.Module.WismoReport.Services;
using InterMail.Module.WismoReport.Shared.Models;

namespace InterMail.Module.WismoReport.Startup
{
    public class ServerStartup : IServerStartup
    {
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
        }

        public void ConfigureMvc(IMvcBuilder mvcBuilder)
        {
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<IWismoReportService, ServerWismoReportService>();
            services.AddTransient<IWismoReportRepository, WismoReportRepository>();
            services.AddDbContextFactory<WismoReportContext>(opt => { }, ServiceLifetime.Transient);
        }
    }
}
