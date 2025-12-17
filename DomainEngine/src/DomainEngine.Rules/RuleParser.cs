using System;
using System.Linq.Expressions;
using System.Reflection;

namespace DomainEngine.Rules
{
    public class RuleParser
    {
        // Simple parser that supports "Property > Value" or "Property == Value"
        // In a real scenario, use Dynamic Linq or a full parser.
        // For MVP: manual string split.

        public bool Evaluate<T>(T entity, string condition)
        {
            try
            {
                // Format: "Property Operator Value", e.g. "Balance > 1000"
                var parts = condition.Split(' ');
                if (parts.Length != 3) return false;

                var propName = parts[0];
                var op = parts[1];
                var valueStr = parts[2];

                var prop = typeof(T).GetProperty(propName);
                if (prop == null) return false;

                var propValue = prop.GetValue(entity);
                
                // Convert valueStr to property type
                var targetType = prop.PropertyType;
                var targetValue = Convert.ChangeType(valueStr, targetType);

                // Compare as Dynamic (simplification)
                dynamic pVal = propValue;
                dynamic tVal = targetValue;

                switch (op)
                {
                    case ">": return pVal > tVal;
                    case "<": return pVal < tVal;
                    case "==": return pVal == tVal;
                    case "!=": return pVal != tVal;
                    case ">=": return pVal >= tVal;
                    case "<=": return pVal <= tVal;
                    default: return false;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
