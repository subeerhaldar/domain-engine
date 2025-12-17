using System;
using System.Collections.Generic;
using System.Linq;
using DomainEngine.Core;

namespace DomainEngine.Orchestrator
{
    public interface IIntentAnalyzer
    {
        WorkflowTemplate Analyze(string userInput, List<WorkflowTemplate> availableWorkflows);
    }

    public class KeywordIntentAnalyzer : IIntentAnalyzer
    {
        public WorkflowTemplate Analyze(string userInput, List<WorkflowTemplate> availableWorkflows)
        {
            if (string.IsNullOrWhiteSpace(userInput)) return null;
            
            var normalizedInput = userInput.ToLower();

            foreach (var workflow in availableWorkflows)
            {
                if (workflow.TriggerKeywords != null)
                {
                    foreach (var keyword in workflow.TriggerKeywords)
                    {
                        if (normalizedInput.Contains(keyword.ToLower()))
                        {
                            return workflow;
                        }
                    }
                }
            }
            return null;
        }
    }
}
