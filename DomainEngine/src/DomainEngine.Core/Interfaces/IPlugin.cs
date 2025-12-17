using System.Collections.Generic;

namespace DomainEngine.Core.Interfaces
{
    public interface IPlugin
    {
        string Name { get; }
        void Initialize();
        void Execute(string eventName, Dictionary<string, object> context);
    }
}
