using System;
using FrikanUtils.Config;
using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Loader.Features.Plugins;
using LabApi.Loader.Features.Plugins.Enums;

namespace FrikanUtils;

/// <summary>
/// The starter plugin for frikan utilities.
/// </summary>
public class FrikanUtilsStarter : Plugin<PluginConfig>
{
    public override string Name => UtilitiesPlugin.Name;
    public override string Description => UtilitiesPlugin.Description;
    public override string Author => UtilitiesPlugin.Author;
    public override Version Version => new(UtilitiesPlugin.CurrentVersion);
    public override Version RequiredApiVersion => new(LabApiProperties.CompiledVersion);
    public override LoadPriority Priority => LoadPriority.Highest;

    public override void Enable() =>UtilitiesPlugin.Enable(this);
    public override void Disable() => UtilitiesPlugin.Disable(this);
}