using System;
using DomainEngine.Core;

namespace DomainEngine.Orchestrator
{
    public class WorkflowEngine
    {
        public void ExecuteWorkflow(WorkflowTemplate workflow)
        {
            Console.WriteLine($"[Orchestrator] Starting Workflow: {workflow.Name}");
            
            foreach (var step in workflow.Steps)
            {
                ExecuteStep(step);
            }

            Console.WriteLine($"[Orchestrator] Workflow '{workflow.Name}' Completed.");
        }

        private void ExecuteStep(string stepName)
        {
            Console.WriteLine($"  -> Executing Step: {stepName}...");
            
            // In a real system, this would use a Mediator or Factory to find the handler.
            // For MVP, we simulate the handlers.
            switch (stepName)
            {
                case "ProvisionSchema":
                    Console.WriteLine("     [SYS] Calling SqlGenerator to provision tenant schema...");
                    // logic simulated here, practically we would call the Generator
                    break;
                case "ApplyDefaultRules":
                    Console.WriteLine("     [SYS] Injecting default rules into TenantConfig...");
                    break;
                case "AuditLog":
                    Console.WriteLine("     [SYS] Writing audit log entry: 'Tenant Created'...");
                    break;
                case "SendEmail":
                    Console.WriteLine("     [SYS] Sending welcome email to admin...");
                    break;
                default:
                    Console.WriteLine($"     [SYS] Step '{stepName}' executed generic logic.");
                    break;
            }
        }
    }
}
