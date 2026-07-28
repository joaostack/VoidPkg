using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using Spectre.Console.Cli;
using VoidPkg;
using static DependencyInjection;

var services = new ServiceCollection();

var registrar = new TypeRegistrar(services);
var app = new CommandApp(registrar);
app.Configure(config =>
{
    config.AddBranch(
        "tools",
        branch =>
        {
            branch.AddCommand<Commands.UpdateCommand>("update");
            branch.AddCommand<Commands.SearchCommand>("search");
            branch.AddCommand<Commands.DownloadCommand>("download");
        }
    );
});

return app.Run(args);


public class Commands
{
    public class UpdateCommand : AsyncCommand
    {
        protected override async Task<int> ExecuteAsync(CommandContext context, CancellationToken cancellationToken)
        {
            await Downloader.DownloadDatabaseAsync();
            return 0;
        }
    }

    public class SearchSettings : CommandSettings
    {
        [CommandOption("-n|--name", isRequired: true)]
        public required string Name { get; set; }
    }
    public class SearchCommand : AsyncCommand<SearchSettings>
    {
        protected override async Task<int> ExecuteAsync(CommandContext context, SearchSettings settings, CancellationToken cancellationToken)
        {
            var target = settings.Name;
            await Search.ReadAsync(target);
            return 0;
        }
    }

    public class DownloadSettings : CommandSettings
    {
        [CommandOption("-n|--name", isRequired: true)]
        public required string Name { get; set; }
    }

    public class DownloadCommand : AsyncCommand<DownloadSettings>
    {
        protected override async Task<int> ExecuteAsync(CommandContext context, DownloadSettings settings, CancellationToken cancellationToken)
        {
            var packageName = settings.Name.Trim();
            if (!File.Exists("db.txt"))
            {
                AnsiConsole.MarkupLine("[bold red]Run update first![/]");
                return 1;
            }

            //barra de progresso de download
            await AnsiConsole.Progress()
               .AutoClear(false)
               .Columns(new ProgressColumn[]
               {
                    new TaskDescriptionColumn(),
                    new ProgressBarColumn(),
                    new PercentageColumn(),
                    new SpinnerColumn()
               })
               .StartAsync(async ctx =>
               {
                   var task = ctx.AddTask($"[blue][[*]][/] [yellow]Downloading...[/]");
                   await Downloader.Download($"{Downloader._mirror}/{packageName}", packageName, task);
               });

            return 0;
        }
    }
}