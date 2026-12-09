namespace FrikanUtils.Modules;

/// <summary>
/// Represents a module that should only be loaded if certain dependencies are present.
/// </summary>
public interface IModule
{
    /// <summary>
    /// Enum representing this module. Can be used by developers to check if a module is present.
    /// </summary>
    public AvailableModules ModuleType { get; }
    
    /// <summary>
    /// The name of the module
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// The description for the module
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Enable this module
    /// </summary>
    public void Enable();

    /// <summary>
    /// Disable this module
    /// </summary>
    public void Disable();

    /// <summary>
    /// Should check whether all dependencies required for this module are present.
    /// </summary>
    /// <returns>Whether all dependencies are present</returns>
    public bool Available();
}