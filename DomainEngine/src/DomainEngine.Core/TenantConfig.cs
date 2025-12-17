using System.Collections.Generic;

namespace DomainEngine.Core
{
    public class TenantConfig
    {
        public string TenantId { get; set; }
        public string Name { get; set; }
        public List<RuleConfig> Rules { get; set; } = new List<RuleConfig>();
    }

    public class RuleConfig
    {
        public string Name { get; set; }
        public string Condition { get; set; } // e.g. "Order.TotalAmount > 1000"
        public string Action { get; set; }    // e.g. "ApplyDiscount(10%)"
    }
}
