using System.Text;
using DomainEngine.Core;

namespace DomainEngine.Generator
{
    public class TenantSchemaGenerator
    {
        private readonly TableGenerator _tableGenerator;

        public TenantSchemaGenerator()
        {
            _tableGenerator = new TableGenerator();
        }

        public string GenerateTenantSchema(TenantConfig tenant, DomainConfig domain)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"-- Schema for Tenant: {tenant.TenantId} ({tenant.Name})");
            sb.AppendLine($"IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = '{tenant.TenantId}')");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"    EXEC('CREATE SCHEMA [{tenant.TenantId}]')");
            sb.AppendLine("END");
            sb.AppendLine("GO");
            sb.AppendLine();

            foreach (var entity in domain.Entities)
            {
                // We need to modify TableGenerator to accept Schema Name
                // But for now, let's just do a hacky replace or overload TableGenerator
                // Ideally traverse: TableGenerator.GenerateCreateTable(entity, schemaName)
                
                sb.AppendLine(GenerateTableForSchema(entity, tenant.TenantId));
            }

            return sb.ToString();
        }

        private string GenerateTableForSchema(EntityConfig entity, string schema)
        {
            // Re-implementing similar logic to TableGenerator but with Schema support
            // In a real refactor, we would update TableGenerator to accept schema.
            // Let's copy-paste-modify for speed/safety in this phase, or better:
            // Update TableGenerator to take optional schema.
            
            var sb = new StringBuilder();
            var fullName = $"[{schema}].[{entity.Name}]";

            sb.AppendLine($"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'{fullName}') AND type in (N'U'))");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"    CREATE TABLE {fullName}(");

            var primaryKeys = new List<string>();

            for (int i = 0; i < entity.Fields.Count; i++)
            {
                var field = entity.Fields[i];
                var sqlType = MapToSqlType(field);
                var nullability = field.IsNullable ? "NULL" : "NOT NULL";
                
                if (field.IsPrimaryKey)
                {
                    primaryKeys.Add(field.Name);
                    nullability = "NOT NULL";
                }

                sb.Append($"        [{field.Name}] {sqlType} {nullability}");

                if (i < entity.Fields.Count - 1 || primaryKeys.Count > 0)
                    sb.AppendLine(",");
                else
                    sb.AppendLine();
            }

            if (primaryKeys.Count > 0)
            {
                sb.AppendLine($"        CONSTRAINT [PK_{schema}_{entity.Name}] PRIMARY KEY CLUSTERED ({string.Join(", ", primaryKeys.Select(pk => $"[{pk}] ASC"))})");
            }

            sb.AppendLine("    );");
            sb.AppendLine("END");
            sb.AppendLine("GO");

            return sb.ToString();
        }

         private string MapToSqlType(FieldConfig field)
        {
             // Duplicate logic from TableGenerator. Ideally keep DRY.
             switch (field.Type.ToLower())
            {
                case "guid": return "uniqueidentifier";
                case "int": return "int";
                case "long": return "bigint";
                case "string": 
                    var length = field.MaxLength.HasValue ? field.MaxLength.Value.ToString() : "MAX";
                    return $"nvarchar({length})";
                case "decimal": return "decimal(18,2)";
                case "datetime": return "datetime2";
                case "bool": return "bit";
                default: return "nvarchar(MAX)";
            }
        }
    }
}
