using System.Text;
using System.Collections.Generic;
using DomainEngine.Core;

namespace DomainEngine.Generator
{
    public class SqlGenerator
    {
        private readonly TableGenerator _tableGenerator;
        private readonly StoredProcGenerator _storedProcGenerator;

        public SqlGenerator()
        {
            _tableGenerator = new TableGenerator();
            _storedProcGenerator = new StoredProcGenerator();
        }

        public string GenerateFullSchema(DomainConfig config)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"-- Generated Schema for Domain: {config.DomainName}");
            sb.AppendLine($"-- Date: {System.DateTime.Now}");
            sb.AppendLine();

            foreach (var entity in config.Entities)
            {
                sb.AppendLine($"-- Entity: {entity.Name}");
                sb.AppendLine(_tableGenerator.GenerateCreateTable(entity));
                sb.AppendLine();
                sb.AppendLine(_storedProcGenerator.GenerateGetAllProc(entity));
                sb.AppendLine();
            }

            return sb.ToString();
        }

        public string GenerateTenantSchemas(DomainConfig domainConfig, List<TenantConfig> tenants)
        {
            var sb = new StringBuilder();
            var tenantGen = new TenantSchemaGenerator();

            foreach (var tenant in tenants)
            {
                sb.AppendLine(tenantGen.GenerateTenantSchema(tenant, domainConfig));
            }
            return sb.ToString();
        }
    }
}
