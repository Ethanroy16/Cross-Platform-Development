using System.Text;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.MauiServices;

/// <summary>Saves to the Documents folder on Windows, and opens the share sheet on a phone.</summary>
public sealed class ExportService(IShare share) : IExportService
{
    // The marker at the start of the file tells Excel that the text is UTF-8.
    private static readonly UTF8Encoding Utf8WithMarker = new(encoderShouldEmitUTF8Identifier: true);

    public async Task<string?> ExportAsync(string fileName, string content)
    {
        if (OperatingSystem.IsWindows())
        {
            string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string savedPath = Path.Combine(documents, fileName);
            await File.WriteAllTextAsync(savedPath, content, Utf8WithMarker);
            return savedPath;
        }

        string sharedPath = Path.Combine(FileSystem.CacheDirectory, fileName);
        await File.WriteAllTextAsync(sharedPath, content, Utf8WithMarker);
        await share.RequestAsync(new ShareFileRequest
        {
            Title = "Export health data",
            File = new ShareFile(sharedPath)
        });

        return null;
    }
}