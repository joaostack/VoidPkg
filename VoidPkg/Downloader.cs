using Spectre.Console;
using System.Text;
using System.Text.RegularExpressions;

namespace VoidPkg
{
    public class Downloader
    {
        public static readonly string _mirror =
            "https://repo-fi.voidlinux.org/current/";

        public static async Task DownloadDatabaseAsync()
        {
            try
            {
                using var httpClient = new HttpClient();// utilizando o using para descartar após a utilização

                var response = await httpClient.GetAsync(
                    _mirror,
                    HttpCompletionOption.ResponseHeadersRead
                );

                response.EnsureSuccessStatusCode();

                await using var stream = await response.Content.ReadAsStreamAsync();
                using var reader = new StreamReader(stream, Encoding.UTF8);

                string html = await reader.ReadToEndAsync();

                var matches = Regex.Matches(
                    html,
                    "href=[\"'](.*?)[\"']"
                );

                await using var fs = new FileStream(
                    "db.txt",
                    FileMode.Create,
                    FileAccess.Write
                );

                using var writer = new StreamWriter(fs);

                foreach (Match match in matches)
                {
                    string package = match.Groups[1].Value;

                    if (package.Trim().ToLower().EndsWith(".xbps"))
                    {
                        if (!string.IsNullOrWhiteSpace(package))
                        {
                            await writer.WriteLineAsync(package);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                AnsiConsole.WriteException(e);
            }
        }

        public static async Task Download(string url, string output, ProgressTask task)
        {
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            task.MaxValue = response.Content.Headers.ContentLength ?? 0;
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                AnsiConsole.MarkupLine("[bold yellow]Package not found[/]");
                task.StopTask();
                return;
            }
            await using var fs = new FileStream(output, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite);
            await using var stream = await response.Content.ReadAsStreamAsync();
            var buffer = new byte[128000]; // 128kb
            int readBytes = 0;
            while ((readBytes = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                //exibir status
                task.Increment(readBytes);
                task.Description = $"[blue][[*]][/] [yellow]{fs.Length} bytes downloaded - Remaining Time {task.RemainingTime.Value.Seconds} seconds...[/]";

                //escrever os dados no arquivo output
                await fs.WriteAsync(buffer, 0, readBytes);
            }
        }
    }
}