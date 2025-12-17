using System.Collections.Generic;
using DomainEngine.CLI;
using DomainEngine.Core.Interfaces;
using Xunit;

namespace DomainEngine.Tests
{
    public class PluginManagerTests
    {
        public class MockPlugin : IPlugin
        {
            public string Name => "MockPlugin";
            public bool WasExecuted { get; private set; }

            public void Initialize() { }

            public void Execute(string eventName, Dictionary<string, object> context)
            {
                WasExecuted = true;
            }
        }

        [Fact]
        public void TriggerEvent_ShouldExecuteRegisteredPlugins()
        {
            var manager = new PluginManager();
            var plugin = new MockPlugin();
            
            manager.RegisterPlugin(plugin);
            manager.TriggerEvent("TestEvent", new Dictionary<string, object>());

            Assert.True(plugin.WasExecuted);
        }
    }
}
