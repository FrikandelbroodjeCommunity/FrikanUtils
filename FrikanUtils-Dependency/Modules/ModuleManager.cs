using System;
using System.Collections.Generic;
using System.Linq;
using FrikanUtils.Modules.Audio;
using FrikanUtils.Modules.Mer;
using LabApi.Features.Console;

namespace FrikanUtils.Modules;

/// <summary>
/// Manages the different modules.
/// </summary>
public static class ModuleManager
{
    private static readonly List<IModule> EnabledModules = [];

    /// <summary>
    /// Check whether the specified module is currently enabled and ready to use.
    /// </summary>
    /// <param name="module">Module to check</param>
    /// <returns>Whether the module is enabled</returns>
    public static bool ModuleEnabled(AvailableModules module)
    {
        return EnabledModules.Any(x => x.ModuleType == module);
    }

    /// <summary>
    /// Check whether all specified modules are currently enabled and ready to use.
    /// </summary>
    /// <param name="modules">Module to check</param>
    /// <returns>Whether the module is enabled</returns>
    public static bool ModulesEnabled(params AvailableModules[] modules)
    {
        return modules.All(ModuleEnabled);
    }
    
    internal static void TryStartAllModules()
    {
        DisableAllModules();

        foreach (var module in GetAvailableModules())
        {
            bool isAvailable;
            try
            {
                isAvailable = module.Available();
            }
            catch (Exception e)
            {
                Logger.Error($"Could not determine whether module {module.Name} is available. {e}");
                continue;
            }

            if (!isAvailable)
            {
                Logger.Warn($"Module {module.Name} is not available.");
                continue;
            }

            try
            {
                module.Enable();
            }
            catch (Exception e)
            {
                Logger.Error($"Could not start available module {module.Name}. {e}");
                continue;
            }
            
            Logger.Info($"Started module: {module.Name}");
            EnabledModules.Add(module);
        }
    }

    internal static void DisableAllModules()
    {
        foreach (var module in EnabledModules)
        {
            try
            {
                module.Disable();
                Logger.Info($"Stopped module: {module.Name}");
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to disable module {module.Name}. {e}");
            }
        }
    }

    private static IEnumerable<IModule> GetAvailableModules()
    {
        return from AvailableModules moduleType in Enum.GetValues(typeof(AvailableModules)) select CreateModule(moduleType);
    }

    private static IModule CreateModule(AvailableModules module)
    {
        return module switch
        {
            AvailableModules.Audio => new AudioModule(),
            AvailableModules.Mer => new MerModule(),
            _ => throw new ArgumentOutOfRangeException(nameof(module), module, null)
        };
    }
}