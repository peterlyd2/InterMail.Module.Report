using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace InterMail.Module.WismoReport.Repository
{
    internal static class WismoReportSources
    {
        public const string Dev = "Dev";
        public const string Staging = "Staging";
        public const string Prod = "Prod";
        public const string Current = "Current";

        public static bool IsDevelopment(IWebHostEnvironment environment) =>
            string.Equals(environment.EnvironmentName, "Development", StringComparison.OrdinalIgnoreCase);

        public static List<string> GetAvailable(IConfiguration configuration, IWebHostEnvironment environment)
        {
            if (!IsDevelopment(environment))
            {
                return new List<string> { Current };
            }

            var sources = new List<string> { Dev };
            if (!string.IsNullOrWhiteSpace(configuration.GetConnectionString("WismoBilerStaging")))
            {
                sources.Add(Staging);
            }
            if (!string.IsNullOrWhiteSpace(configuration.GetConnectionString("WismoBilerProduction")))
            {
                sources.Add(Prod);
            }
            return sources;
        }

        public static string Resolve(string sourceEnvironment, IWebHostEnvironment environment, IConfiguration configuration)
        {
            if (!IsDevelopment(environment))
            {
                return Current;
            }

            var source = string.IsNullOrWhiteSpace(sourceEnvironment) ? Dev : sourceEnvironment;
            if (source == Dev)
            {
                return Dev;
            }
            if ((source == Staging || source == Prod) && GetAvailable(configuration, environment).Contains(source))
            {
                return source;
            }

            throw new ArgumentException($"Wismo source '{source}' is not configured.", nameof(sourceEnvironment));
        }

        public static string GetConnectionStringKey(string sourceEnvironment) => sourceEnvironment switch
        {
            Staging => "WismoBilerStaging",
            Prod => "WismoBilerProduction",
            _ => throw new ArgumentException($"Unsupported Wismo source '{sourceEnvironment}'.", nameof(sourceEnvironment))
        };
    }
}
