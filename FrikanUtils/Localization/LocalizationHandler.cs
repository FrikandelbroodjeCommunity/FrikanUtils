using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using LabApi.Features.Console;
using LabApi.Loader;
using LabApi.Loader.Features.Plugins;

namespace FrikanUtils.Localization;

public static class LocalizationHandler
{
    private const string LocalizationDir = "Localizations";

    private static string _localizationPath = Path.Combine(
        UtilitiesPlugin.Instance.GetConfigDirectory().FullName,
        LocalizationDir
    );
    
    private static readonly HttpClient HttpClient = new();
    
    public static async Task DownloadLocalization(this Plugin plugin, string url, string subFile = null)
    {
        if (!Directory.Exists(_localizationPath))
        {
            Directory.CreateDirectory(_localizationPath);
        }

        var path = Path.Combine(_localizationPath,
            $"{plugin.Version.Major}.{plugin.Version.Minor}.{plugin.Version.Build}.{plugin.Version.Revision}.{plugin.Name}.csv");
        if (File.Exists(path))
        {
            return;
        }
        
        url = string.Format(url, plugin.Version.Major, plugin.Version.Minor, plugin.Version.Build, plugin.Version.Revision);
        Logger.Debug($"Downloading plugin localization {subFile} for {plugin.Name} ({plugin.Version}) from {url}",
            UtilitiesPlugin.PluginConfig.Debug);
        
        var response = await HttpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            return;
        }
        
        File.WriteAllBytes(path, await response.Content.ReadAsByteArrayAsync());
        LoadLocalization(path);
    }
    
    public static void LoadLocalization(string path)
    {
        
    }

    internal static void LoadAllLocalizations()
    {
        
    }
}