using FrikanUtils.GlobalSettings;
using FrikanUtils.Modules.Audio.GlobalSettings;
using FrikanUtils.Modules.Audio.Players;

namespace FrikanUtils.Modules.Audio;

/// <summary>
/// Module to allow custom in-game audio using NVorbis.
/// </summary>
public class AudioModule : RequireAssemblyModule
{
    /// <inheritdoc />
    public override AvailableModules ModuleType => AvailableModules.Audio;

    /// <inheritdoc />
    public override string Name => "Audio Module";

    /// <inheritdoc />
    public override string AssemblyName => "NVorbis";

    /// <inheritdoc />
    public override string Description => "Audio module for FrikanUtils";
    
    private readonly MuteSetting _muteSetting = new();
    private readonly VolumeSetting _volumeSetting = new();
    private readonly SpeakerVolumeSetting _speakerVolumeSetting = new();

    /// <inheritdoc />
    public override void Enable()
    {
        AudioSystem.RegisterEvents();

        GlobalSettingsHandler.RegisterSetting(_muteSetting);
        GlobalSettingsHandler.RegisterSetting(_volumeSetting);
        GlobalSettingsHandler.RegisterSetting(_speakerVolumeSetting);
    }

    /// <inheritdoc />
    public override void Disable()
    {
        AudioSystem.UnregisterEvents();

        GlobalSettingsHandler.UnregisterSetting(_muteSetting);
        GlobalSettingsHandler.UnregisterSetting(_volumeSetting);
        GlobalSettingsHandler.UnregisterSetting(_speakerVolumeSetting);
    }

    /// <inheritdoc />
    public override bool Available()
    {
        return base.Available() && UtilitiesPlugin.PluginConfig.AudioConfig.IsEnabled;
    }
}