using System;
using System.Linq;

namespace FrikanUtils.Modules;

/// <summary>
/// Module that requires a specific assembly to be present.
/// </summary>
public abstract class RequireAssemblyModule : IModule
{
    /// <inheritdoc />
    public abstract AvailableModules ModuleType { get; }
    
    /// <inheritdoc />
    public abstract string Name { get; }
    
    /// <summary>
    /// Name of the assembly that is required for this module.
    /// </summary>
    public abstract string AssemblyName { get; }
    
    /// <inheritdoc />
    public abstract string Description { get; }
    
    /// <inheritdoc />
    public abstract void Enable();
    
    /// <inheritdoc />
    public abstract void Disable();
    
    /// <inheritdoc />
    public virtual bool Available()
    {
        return AppDomain.CurrentDomain.GetAssemblies().Any(x => x.GetName().Name == AssemblyName);
    }
}