using HarmonyLib;

namespace FrikanUtils.Modules.Mer;

/// <summary>
/// The plugin for the Project MER module.
/// </summary>
public class MerModule : RequireAssemblyModule
{
    /// <inheritdoc />
    public override AvailableModules ModuleType => AvailableModules.Mer;

    /// <inheritdoc />
    public override string Name => "MER Module";

    /// <inheritdoc />
    public override string AssemblyName => "MER";

    /// <inheritdoc />
    public override string Description => "Helpers to make working with FrikanUtils and MER easier.";

    /// <summary>
    /// Instance of the plugin.
    /// </summary>
    public static MerModule Instance { get; private set; }

    private readonly Harmony _harmony = new("com.frikandelbroodje.frikanutils-mer");

    /// <inheritdoc />
    public override void Enable()
    {
        Instance = this;
        _harmony.PatchAll();
        MerEventHandler.RegisterEvents();
    }

    /// <inheritdoc />
    public override void Disable()
    {
        _harmony.UnpatchAll();
        MerEventHandler.UnregisterEvents();
    }
}