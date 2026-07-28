using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace VoidPkg
{
    public class Search
    {
        public static async Task ReadAsync(string target)
        {
            var content = await File.ReadAllLinesAsync("db.txt");
            await Parallel.ForEachAsync(content, async (line, cancellationToken) =>
            {
                if (line.Contains(target, StringComparison.OrdinalIgnoreCase))//verificar se contém o nome do pacote na lista
                {
                    AnsiConsole.MarkupInterpolated($"[bold green]>[/] [bold white]{line}[/]\n");
                }

                await Task.CompletedTask;
            });
        }
    }
}
