using System;
using System.Collections.Generic;
using DomainEngine.Core.Interfaces;

namespace DomainEngine.Plugins
{
    public class BillingPlugin : IPlugin
    {
        public string Name => "BillingPlugin";

        public void Initialize()
        {
            Console.WriteLine($"[{Name}] Initialized. Listening for 'TenantProvisioned' events.");
        }

        public void Execute(string eventName, Dictionary<string, object> context)
        {
            if (eventName == "TenantProvisioned")
            {
                var tenantId = context.ContainsKey("TenantId") ? context["TenantId"] : "Unknown";
                Console.WriteLine($"[{Name}] Event Received: {eventName}");
                Console.WriteLine($"[{Name}] Generating invoice for Tenant: {tenantId}...");
                Console.WriteLine($"[{Name}] Invoice sent to admin@domain.com");
            }
        }
    }
}
