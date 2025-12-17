using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Text.Json;
using DomainEngine.Core;
using DomainEngine.Generator;
using DomainEngine.Orchestrator;

namespace DomainEngine.CLI
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: DomainEngine.CLI <path-to-domain.json>");
                return;
            }

            var inputPath = args[0];
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Error: File not found: {inputPath}");
                return;
            }

            try
            {
                var jsonString = File.ReadAllText(inputPath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip
                };

                var config = JsonSerializer.Deserialize<DomainConfig>(jsonString, options);
                
                if (config == null)
                {
                     Console.WriteLine("Error: Failed to deserialize configuration.");
                     return;
                }

                Console.WriteLine($"Processing Domain: {config.DomainName}...");

                // 2. Generate Base Domain Schema (Optional, maybe we only want tenant schemas?)
                // For now, let's keep generating base schema in output.sql
                var generator = new SqlGenerator();
                var baseSql = generator.GenerateFullSchema(config);
                
                var sb = new StringBuilder();
                sb.AppendLine("-- BASE DOMAIN SCHEMA");
                sb.AppendLine(baseSql);

                // 3. Load Tenant Configs (Mocking for now as we don't have separate tenants file passed in CLI yet)
                // In real implementation we'd read another file. Let's look for "tenants.json" in current dir.
                var tenantFile = "tenants.json";
                if (File.Exists(tenantFile))
                {
                    Console.WriteLine("Found tenants.json, generating tenant schemas...");
                    var tenantJson = File.ReadAllText(tenantFile);
                    var tenants = JsonSerializer.Deserialize<List<TenantConfig>>(tenantJson, options);
                    
                    var tenantSql = generator.GenerateTenantSchemas(config, tenants);
                    sb.AppendLine("-- TENANT SCHEMAS");
                    sb.AppendLine(tenantSql);

                    // 4. Rule Engine Demo
                    Console.WriteLine("Running Rule Engine Simulation...");
                    var ruleParser = new DomainEngine.Rules.RuleParser();
                    
                    // Hacky: finding Entity type to simulate is hard dynamically without reflection on generated classes (which don't exist yet).
                    // So we will use a dynamic object or specific knowledge of the "Account" entity for demo.
                    
                    // Let's create a Mock object that matches "Account"
                    // We can't use the real class because it's DB schema.
                    // We'll use an anonymous type for the demo.
                    
                    var mockAccount = new { Balance = 1500.00m, IsActive = true };
                    Console.WriteLine($"Mock Entity: Account {{ Balance = {mockAccount.Balance}, IsActive = {mockAccount.IsActive} }}");

                    foreach (var tenant in tenants)
                    {
                        Console.WriteLine($"Evaluating Rules for Tenant: {tenant.TenantId}");
                        foreach (var rule in tenant.Rules)
                        {
                            // "Balance > 1000"
                            // We need to match property name "Balance" on anonymous type.
                            // Our parser uses reflection. Anonymous types have properties, so it should work if names match.
                            
                            bool matches = ruleParser.Evaluate(mockAccount, rule.Condition);
                            Console.WriteLine($"  - Rule '{rule.Name}': Condition '{rule.Condition}' => {matches}");
                            if (matches)
                            {
                                Console.WriteLine($"    -> ACTION TRIGGERED: {rule.Action}");
                            }
                        }
                    }
                }
                else 
                {
                     Console.WriteLine("No tenants.json found. Skipping tenant generation.");
                }
                
                var outputPath = "output.sql";
                File.WriteAllText(outputPath, sb.ToString());

                // 5. Workflow Orchestration Demo
                var workflowsFile = "workflows.json";
                if (File.Exists(workflowsFile))
                {
                    Console.WriteLine("\n--- Phase 3: Agent-Orchestrated Workflows ---");
                    Console.WriteLine("Loading Workflow Templates...");
                    var workflowJson = File.ReadAllText(workflowsFile);
                    var workflowTemplates = JsonSerializer.Deserialize<List<WorkflowTemplate>>(workflowJson, options);

                    var analyzer = new KeywordIntentAnalyzer();
                    var engine = new WorkflowEngine();

                    // Simulating User Input
                    // In a real CLI, we might ask: Console.ReadLine();
                    string[] simulatedInputs = { "I want to onboard a new banking tenant", "Please setup billing for client" };

                    foreach(var input in simulatedInputs)
                    {
                        Console.WriteLine($"\n[USER] \"{input}\"");
                        Console.WriteLine("[AGENT] Analyzing Intent...");
                        
                        var matchedWorkflow = analyzer.Analyze(input, workflowTemplates);
                        
                        if (matchedWorkflow != null)
                        {
                            Console.WriteLine($"[AGENT] Intent Detected: {matchedWorkflow.Name}");
                            engine.ExecuteWorkflow(matchedWorkflow);
                        }
                        else
                        {
                            Console.WriteLine("[AGENT] No matching workflow found.");
                        }
                    }
                }
                else
                {
                     Console.WriteLine("No workflows.json found. Skipping workflow demo.");
                }

                // 6. Extensibility Demo
                Console.WriteLine("\n--- Phase 4: Plugin Extensibility ---");
                var pluginManager = new PluginManager();
                
                // In a real app, we'd load these via Reflection from a folder.
                pluginManager.RegisterPlugin(new DomainEngine.Plugins.BillingPlugin());

                // Simulate "Tenant Provisioned" event
                var eventContext = new Dictionary<string, object>
                {
                    { "TenantId", "GoldCorp" },
                    { "Timestamp", DateTime.Now }
                };

                pluginManager.TriggerEvent("TenantProvisioned", eventContext);

                Console.WriteLine("\nDone.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }
    }
}
