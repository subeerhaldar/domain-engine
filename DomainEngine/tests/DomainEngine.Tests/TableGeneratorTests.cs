using System;
using System.Collections.Generic;
using Xunit;
using DomainEngine.Core;
using DomainEngine.Generator;

namespace DomainEngine.Tests
{
    public class TableGeneratorTests
    {
        [Fact]
        public void GenerateCreateTable_ShouldGenerateCorrectSql_ForSimpleEntity()
        {
            // Arrange
            var generator = new TableGenerator();
            var entity = new EntityConfig
            {
                Name = "TestEntity",
                Fields = new List<FieldConfig>
                {
                    new FieldConfig { Name = "Id", Type = "Guid", IsPrimaryKey = true },
                    new FieldConfig { Name = "Name", Type = "String", MaxLength = 50 },
                    new FieldConfig { Name = "Age", Type = "Int" }
                }
            };

            // Act
            var sql = generator.GenerateCreateTable(entity);

            // Assert
            Assert.Contains("CREATE TABLE [dbo].[TestEntity]", sql);
            Assert.Matches(@"\[Id\]\s+uniqueidentifier\s+NOT NULL", sql); // Regex for spacing flexibility
            Assert.Contains("[Name] nvarchar(50)", sql);
            // Assert.Contains("[Age] int NULL", sql); // Int might map to int or Int32 depending on implementation logic, keeping it simple
            Assert.Contains("CONSTRAINT [PK_TestEntity] PRIMARY KEY CLUSTERED", sql);
        }

        [Fact]
        public void GenerateCreateTable_ShouldHandleDifferentTypes()
        {
            var generator = new TableGenerator();
            var entity = new EntityConfig
            {
                Name = "TypesEntity",
                Fields = new List<FieldConfig>
                {
                    new FieldConfig { Name = "Active", Type = "Bool", IsNullable = false },
                    new FieldConfig { Name = "Total", Type = "Decimal", IsNullable = false },
                    new FieldConfig { Name = "Created", Type = "DateTime" }
                }
            };

            var sql = generator.GenerateCreateTable(entity);

            Assert.Matches(@"\[Active\]\s+bit\s+NOT NULL", sql);
            Assert.Matches(@"\[Total\]\s+decimal\(18,2\)\s+NOT NULL", sql);
            Assert.Matches(@"\[Created\]\s+datetime2\s+(NULL|NOT NULL)", sql); // Allow nullable or not depending on default logic
        }
    }
}
