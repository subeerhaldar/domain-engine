using System.Text;
using DomainEngine.Core;

namespace DomainEngine.Generator
{
    public class TableGenerator
    {
        public string GenerateCreateTable(EntityConfig entity)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[{entity.Name}]') AND type in (N'U'))");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"    CREATE TABLE [dbo].[{entity.Name}](");

            var primaryKeys = new List<string>();

            for (int i = 0; i < entity.Fields.Count; i++)
            {
                var field = entity.Fields[i];
                var sqlType = MapToSqlType(field);
                var nullability = field.IsNullable ? "NULL" : "NOT NULL";
                var comma = (i == entity.Fields.Count - 1 && primaryKeys.Count == 0) ? "" : ","; // Simplified logic, tricky with PK constraints

                if (field.IsPrimaryKey)
                {
                    primaryKeys.Add(field.Name);
                    nullability = "NOT NULL"; // PKs must be not null
                }

                sb.Append($"        [{field.Name}] {sqlType} {nullability}");
                
                // If it's the last field and we have no PKs to add as a separate constraint (though usually we do)
                // But better to always add constraint separately or inline. 
                // Let's add comma if it's not the last line of definitions.
                if (i < entity.Fields.Count - 1 || primaryKeys.Count > 0)
                {
                   sb.AppendLine(",");
                }
                else
                {
                   sb.AppendLine();
                }
            }

            if (primaryKeys.Count > 0)
            {
                sb.AppendLine($"        CONSTRAINT [PK_{entity.Name}] PRIMARY KEY CLUSTERED ({string.Join(", ", primaryKeys.Select(pk => $"[{pk}] ASC"))})");
            }

            sb.AppendLine("    );");
            sb.AppendLine("END");
            sb.AppendLine("GO"); // T-SQL batch separator

            return sb.ToString();
        }

        private string MapToSqlType(FieldConfig field)
        {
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
                case "bool": 
                case "boolean": return "bit";
                default: return "nvarchar(MAX)"; // Fallback
            }
        }
    }
}
