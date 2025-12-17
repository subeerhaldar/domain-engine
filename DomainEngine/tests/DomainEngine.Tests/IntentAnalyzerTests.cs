using System.Collections.Generic;
using DomainEngine.Core;
using DomainEngine.Orchestrator;
using Xunit;

namespace DomainEngine.Tests
{
    public class IntentAnalyzerTests
    {
        [Fact]
        public void Analyze_ShouldReturnCorrectWorkflow_WhenKeywordsMatch()
        {
            var analyzer = new KeywordIntentAnalyzer();
            var workflows = new List<WorkflowTemplate>
            {
                new WorkflowTemplate { Name = "Onboarding", TriggerKeywords = new List<string> { "onboard", "new" } },
                new WorkflowTemplate { Name = "Billing", TriggerKeywords = new List<string> { "invoice", "pay" } }
            };

            var result = analyzer.Analyze("I want to onboard a tenant", workflows);
            
            Assert.NotNull(result);
            Assert.Equal("Onboarding", result.Name);
        }

        [Fact]
        public void Analyze_ShouldReturnNull_WhenNoKeywordsMatch()
        {
            var analyzer = new KeywordIntentAnalyzer();
            var workflows = new List<WorkflowTemplate>
            {
                new WorkflowTemplate { Name = "Onboarding", TriggerKeywords = new List<string> { "onboard" } }
            };

            var result = analyzer.Analyze("Hello world", workflows);
            
            Assert.Null(result);
        }
    }
}
