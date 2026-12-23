using DevToys.Core;

namespace DevToys.Linux.Core;

internal static class Constants
{
    // Reverse-DNS application id. Keep it in sync with the desktop entry,
    // the AppStream metainfo file and the installed icon name.
    internal const string ApplicationId = "app.devtoys.DevToys";

    internal static readonly string AppCacheDirectory = GetAppCacheDirectory();

    internal static string PluginInstallationFolder => Path.Combine(AppCacheDirectory, "Plugins");

    internal static string AppTempFolder => Path.Combine(AppCacheDirectory, "Temp");

    private static string GetAppCacheDirectory()
    {
        string? applicationDataRootFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        if (string.IsNullOrEmpty(applicationDataRootFolder))
        {
            applicationDataRootFolder = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
        }

        if (string.IsNullOrEmpty(applicationDataRootFolder))
        {
            string userHomeFolderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            applicationDataRootFolder = Path.Combine(userHomeFolderPath, ".local", "share");
        }

        return Path.Combine(applicationDataRootFolder, AppHelper.IsPreviewVersion.Value ? "devtoys-preview" : "devtoys");
    }
}
