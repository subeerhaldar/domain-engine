using DomainEngine.Rules;
using Xunit;

namespace DomainEngine.Tests
{
    public class RuleParserTests
    {
        private class MockEntity
        {
            public decimal Amount { get; set; }
            public string Status { get; set; }
            public int Value { get; set; }
        }

        [Fact]
        public void Evaluate_ShouldReturnTrue_WhenConditionMet()
        {
            var parser = new RuleParser();
            var entity = new MockEntity { Amount = 100, Status = "Active" };

            Assert.True(parser.Evaluate(entity, "Amount > 50"));
            Assert.True(parser.Evaluate(entity, "Amount == 100"));
            Assert.True(parser.Evaluate(entity, "Amount >= 100"));
            Assert.True(parser.Evaluate(entity, "Status == Active")); // String comparison might need quotes handling in real parser, but MVP check
        }

        [Fact]
        public void Evaluate_ShouldReturnFalse_WhenConditionNotMet()
        {
            var parser = new RuleParser();
            var entity = new MockEntity { Amount = 100 };

            Assert.False(parser.Evaluate(entity, "Amount < 50"));
            Assert.False(parser.Evaluate(entity, "Amount != 100"));
        }

        [Fact]
        public void Evaluate_ShouldHandleDifferentTypes()
        {
             var parser = new RuleParser();
             var entity = new MockEntity { Value = 5 };

             Assert.True(parser.Evaluate(entity, "Value == 5"));
             Assert.False(parser.Evaluate(entity, "Value > 10"));
        }
    }
}
