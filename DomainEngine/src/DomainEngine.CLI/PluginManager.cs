using System;
using System.Collections.Generic;
using DomainEngine.Core.Interfaces;

namespace DomainEngine.CLI
{
    public class PluginManager
    {
        private readonly List<IPlugin> _plugins = new List<IPlugin>();

        public void RegisterPlugin(IPlugin plugin)
        {
            plugin.Initialize();
            _plugins.Add(plugin);
            Console.WriteLine($"[PluginManager] Registered: {plugin.Name}");
        }

        public void TriggerEvent(string eventName, Dictionary<string, object> context)
        {
            Console.WriteLine($"\n[PluginManager] Triggering Event: '{eventName}'");
            foreach (var plugin in _plugins)
            {
                try
                {
                    plugin.Execute(eventName, context);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[PluginManager] Error in plugin {plugin.Name}: {ex.Message}");
                }
            }
        }
    }
}
