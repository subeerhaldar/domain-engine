using System.Collections.Generic;

namespace DomainEngine.Core
{
    public class WorkflowTemplate
    {
        public string Name { get; set; } // e.g. "Onboarding"
        public List<string> TriggerKeywords { get; set; } // e.g. ["onboard", "new client", "setup"]
        public List<string> Steps { get; set; } // e.g. ["ProvisionSchema", "ApplyDefaultRules", "SendEmail"]
    }
}
