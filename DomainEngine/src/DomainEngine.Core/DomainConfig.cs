using System.Collections.Generic;

namespace DomainEngine.Core
{
    public class DomainConfig
    {
        public string DomainName { get; set; }
        public List<EntityConfig> Entities { get; set; } = new List<EntityConfig>();
    }

    public class EntityConfig
    {
        public string Name { get; set; }
        public List<FieldConfig> Fields { get; set; } = new List<FieldConfig>();
    }

    public class FieldConfig
    {
        public string Name { get; set; }
        public string Type { get; set; } // e.g., "Guid", "String", "Decimal", "Int", "DateTime"
        public bool IsPrimaryKey { get; set; }
        public bool IsNullable { get; set; }
        public int? MaxLength { get; set; } // For Strings
    }
}
