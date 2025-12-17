using System.Text;
using DomainEngine.Core;

namespace DomainEngine.Generator
{
    public class StoredProcGenerator
    {
        public string GenerateGetAllProc(EntityConfig entity)
        {
            var sb = new StringBuilder();
            var procName = $"sp_Get{entity.Name}s"; // Simple pluralization for now

            sb.AppendLine($"IF OBJECT_ID('[dbo].[{procName}]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[{procName}];");
            sb.AppendLine("GO");
            sb.AppendLine($"CREATE PROCEDURE [dbo].[{procName}]");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine("    SET NOCOUNT ON;");
            sb.AppendLine($"    SELECT * FROM [dbo].[{entity.Name}];");
            sb.AppendLine("END");
            sb.AppendLine("GO");

            return sb.ToString();
        }
        
        // Add more methods like GenerateInsertProc, etc. later
    }
}
