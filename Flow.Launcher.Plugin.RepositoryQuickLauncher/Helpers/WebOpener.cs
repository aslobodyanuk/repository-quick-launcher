using System;
using System.Diagnostics;
using Flow.Launcher.Plugin.RepositoryQuickLauncher.Models;

namespace Flow.Launcher.Plugin.RepositoryQuickLauncher.Helpers;

public static class WebOpener
{
    public static string BuildUrl(string webUrlTemplate, Repository repository)
    {
        return webUrlTemplate.Replace(
            Constants.RepositoryNamePlaceholder,
            Uri.EscapeDataString(repository.Name),
            StringComparison.Ordinal
        );
    }

    public static void Open(Repository repository, PluginInitContext context, string webUrlTemplate)
    {
        string url = BuildUrl(webUrlTemplate, repository);

        try
        {
            _ = Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            context.API.ShowMsg($"Error opening {repository.Name} in web", ex.Message);
        }
    }
}
