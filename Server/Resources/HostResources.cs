using System;
using System.Collections.Generic;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Shared;

namespace InterMail.Module.WismoReport.Server.Resources
{
    internal class HostResources : IHostResources
    {
        public List<Resource> Resources => new List<Resource>()
        {
            new Resource
            {
                ResourceType = ResourceType.Stylesheet,
                Url = "_content/Syncfusion.Blazor/styles/bootstrap5.3.css"
            },
            new Resource
            {
                ResourceType = ResourceType.Stylesheet,
                Url = "_content/Syncfusion.Blazor/styles/material3.css"
            }
        };
    }
}
