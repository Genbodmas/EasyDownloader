using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace EasyDownload.Services
{
    public static class FileDownloader
    {
        private static readonly HttpClient _http = new HttpClient()
        {
            Timeout = TimeSpan.FromMinutes(30)
        };

        public static async Task DownloadAsync(string url, string filePath, CancellationToken ct)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            using var resp = await _http.GetAsync(url.Trim(), HttpCompletionOption.ResponseHeadersRead, ct);
            resp.EnsureSuccessStatusCode();

            await using var net = await resp.Content.ReadAsStreamAsync(ct);
            await using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true);
            await net.CopyToAsync(fs, ct);
        }
    }
}
