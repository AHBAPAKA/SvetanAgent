using System.Diagnostics;
using Serilog;
using Spectre.Console;
using SvetanAgent.Core.Services;
using SvetanAgent.Creative.Services;
using SvetanAgent.Shared.Models;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .CreateLogger();

var app = new SvetanAgentCLI();
await app.RunAsync(args);

public class SvetanAgentCLI
{
    private readonly IPhotoManager _photoManager;
    private readonly OllamaClient _ollamaClient;
    private readonly CaptionGenerator _captionGenerator;
    private readonly PoemGenerator _poemGenerator;
    private readonly ConsistencyChecker _consistencyChecker;

    public SvetanAgentCLI()
    {
        _photoManager = new PhotoManager();
        _ollamaClient = new OllamaClient();
        _captionGenerator = new CaptionGenerator(_ollamaClient);
        _poemGenerator = new PoemGenerator(_ollamaClient);
        _consistencyChecker = new ConsistencyChecker(_ollamaClient);
    }

    public async Task RunAsync(string[] args)
    {
        AnsiConsole.MarkupLine("[bold cyan]═══════════════════════════════════════════════════════[/]");
        AnsiConsole.MarkupLine("[bold cyan]  SVETAN Agent - Bilingual Poetry from Travel Photos  [/]");
        AnsiConsole.MarkupLine("[bold cyan]═══════════════════════════════════════════════════════[/]");
        AnsiConsole.WriteLine();

        if (args.Length == 0)
        {
            await ShowMenu();
            return;
        }

        string command = args[0].ToLower();
        switch (command)
        {
            case "process":
                if (args.Length < 2)
                {
                    AnsiConsole.MarkupLine("[red]Error: Missing photo path or directory[/]");
                    AnsiConsole.WriteLine("Usage: SvetanAgent process <photo-path> [--mood <mood-name>]");
                    return;
                }
                await ProcessPhotos(args[1], args);
                break;

            case "check-ollama":
                await CheckOllamaConnection();
                break;

            case "help":
                ShowHelp();
                break;

            default:
                AnsiConsole.MarkupLine($"[red]Unknown command: {command}[/]");
                ShowHelp();
                break;
        }
    }

    private async Task ShowMenu()
    {
        while (true)
        {
            AnsiConsole.WriteLine();
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold cyan]What would you like to do?[/]")
                    .AddChoices(
                        "Process Photo Directory",
                        "Check Ollama Connection",
                        "View Help",
                        "Exit"
                    )
            );

            switch (choice)
            {
                case "Process Photo Directory":
                    var directory = AnsiConsole.Ask<string>("[cyan]Enter directory path:[/]");
                    if (Directory.Exists(directory))
                    {
                        await ProcessPhotos(directory, null);
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"[red]Directory not found: {directory}[/]");
                    }
                    break;

                case "Check Ollama Connection":
                    await CheckOllamaConnection();
                    break;

                case "View Help":
                    ShowHelp();
                    break;

                case "Exit":
                    AnsiConsole.MarkupLine("[bold green]Goodbye![/]");
                    return;
            }
        }
    }

    private async Task ProcessPhotos(string pathArg, string[] args)
    {
        try
        {
            // Determine if path is file or directory
            bool isDirectory = Directory.Exists(pathArg);
            bool isFile = File.Exists(pathArg);

            if (!isDirectory && !isFile)
            {
                AnsiConsole.MarkupLine($"[red]Error: Path not found: {pathArg}[/]");
                return;
            }

            // Parse --mood argument if present
            MoodClassification? forcedMood = null;
            if (args != null && Array.IndexOf(args, "--mood") >= 0)
            {
                int moodIndex = Array.IndexOf(args, "--mood") + 1;
                if (moodIndex < args.Length)
                {
                    string moodName = args[moodIndex];
                    if (Enum.TryParse<MoodClassification>(moodName, ignoreCase: true, out var mood))
                    {
                        forcedMood = mood;
                    }
                }
            }

            List<Photo> photos = new();

            if (isFile)
            {
                var photo = await _photoManager.LoadPhotoAsync(pathArg);
                if (photo != null)
                    photos.Add(photo);
            }
            else
            {
                photos = await _photoManager.ScanDirectoryAsync(pathArg);
            }

            if (photos.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No photos found.[/]");
                return;
            }

            AnsiConsole.MarkupLine($"[bold green]Found {photos.Count} photo(s)[/]");
            AnsiConsole.WriteLine();

            // Check Ollama before processing
            var ollamaHealthy = await _ollamaClient.CheckHealthAsync();
            if (!ollamaHealthy)
            {
                AnsiConsole.MarkupLine("[red]✗ Ollama is not available at http://localhost:11434[/]");
                AnsiConsole.MarkupLine("[yellow]Please start Ollama: ollama serve[/]");
                return;
            }

            AnsiConsole.MarkupLine("[green]✓ Ollama connected[/]");
            AnsiConsole.WriteLine();

            // Process each photo
            await AnsiConsole.Progress()
                .StartAsync(async ctx =>
                {
                    var task = ctx.AddTask("[cyan]Processing photos...[/]", maxValue: photos.Count);

                    foreach (var photo in photos)
                    {
                        task.Description = $"[cyan]Processing {Path.GetFileName(photo.FilePath)}[/]";

                        // Determine mood and store it on the photo
                        var mood = forcedMood ?? photo.DetectedMood ?? MoodClassification.Alpine;
                        photo.DetectedMood = mood;

                        try
                        {
                            // Generate caption
                            var caption = await _captionGenerator.GenerateCaptionAsync(
                                Path.GetFileName(photo.FilePath),
                                mood,
                                photo.Description ?? ""
                            );
                            photo.Caption = caption;

                            // Generate English poem
                            var englishPoem = await _poemGenerator.GenerateEnglishPoemAsync(
                                caption.Text,
                                mood,
                                photo.Description ?? ""
                            );
                            if (englishPoem != null)
                            {
                                photo.Poems ??= new List<Poem>();
                                photo.Poems.Add(englishPoem);
                            }

                            // Generate Russian poem
                            var russianPoem = await _poemGenerator.GenerateRussianPoemAsync(
                                caption.Text,
                                mood,
                                photo.Description ?? ""
                            );
                            if (russianPoem != null)
                            {
                                photo.Poems.Add(russianPoem);
                            }

                            // Validate consistency
                            if (photo.Poems?.Count == 2)
                            {
                                var consistency = await _consistencyChecker.ValidateConsistencyAsync(
                                    caption.Text,
                                    photo.Poems[0].Text,
                                    photo.Poems[1].Text,
                                    mood
                                );
                                photo.ConsistencyScore = consistency.QualityScore;
                            }

                            // Save output
                            await SavePhotoOutput(photo);
                            AnsiConsole.MarkupLine($"  [green]✓[/] {Path.GetFileName(photo.FilePath)}");
                        }
                        catch (Exception ex)
                        {
                            AnsiConsole.MarkupLine($"  [red]✗[/] {Path.GetFileName(photo.FilePath)}: {ex.Message}");
                            Log.Error(ex, "Error processing photo");
                        }

                        task.Increment(1);
                    }
                });

            AnsiConsole.MarkupLine("[bold green]Processing complete![/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
            Log.Error(ex, "Fatal error during processing");
        }
    }

    private async Task SavePhotoOutput(Photo photo)
    {
        var outputDir = Path.Combine(Path.GetDirectoryName(photo.FilePath) ?? ".", "output");
        Directory.CreateDirectory(outputDir);

        var baseName = Path.GetFileNameWithoutExtension(photo.FilePath);
        var captionPath = Path.Combine(outputDir, $"{baseName}_caption.md");

        var markdown = new List<string>
        {
            $"# {baseName}",
            "",
            "## Caption",
            $"> {photo.Caption?.Text ?? "[Generated caption]"} ",
            "",
            "## Mood",
            $"`{photo.DetectedMood ?? MoodClassification.Alpine}`",
            ""
        };

        if (photo.Poems?.Count >= 1)
        {
            markdown.Add("## English Poem");
            markdown.Add("```");
            foreach (var line in photo.Poems[0].Text.Split('\n'))
            {
                if (!string.IsNullOrWhiteSpace(line))
                    markdown.Add(line);
            }
            markdown.Add("```");
            markdown.Add("");
        }

        if (photo.Poems?.Count >= 2)
        {
            markdown.Add("## Russian Poem");
            markdown.Add("```");
            foreach (var line in photo.Poems[1].Text.Split('\n'))
            {
                if (!string.IsNullOrWhiteSpace(line))
                    markdown.Add(line);
            }
            markdown.Add("```");
            markdown.Add("");
        }

        if (photo.ConsistencyScore.HasValue)
        {
            markdown.Add("## Quality Score");
            markdown.Add($"`{photo.ConsistencyScore}/10`");
        }

        await File.WriteAllLinesAsync(captionPath, markdown);
    }

    private async Task CheckOllamaConnection()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[cyan]Checking Ollama connection...[/]");

        var isHealthy = await _ollamaClient.CheckHealthAsync();

        if (isHealthy)
        {
            AnsiConsole.MarkupLine("[green]✓ Ollama is available[/]");
            AnsiConsole.MarkupLine("[cyan]  URL: http://localhost:11434[/]");
            AnsiConsole.MarkupLine("[cyan]  Model: mistral (or configured model)[/]");
        }
        else
        {
            AnsiConsole.MarkupLine("[red]✗ Ollama is not available[/]");
            AnsiConsole.MarkupLine("[yellow]Start Ollama with: ollama serve[/]");
            AnsiConsole.MarkupLine("[yellow]Download mistral with: ollama pull mistral[/]");
        }

        AnsiConsole.WriteLine();
    }

    private void ShowHelp()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[bold cyan]╔═══════════════════════════════════════════════════════════╗[/]");
        AnsiConsole.MarkupLine("[bold cyan]║             SVETAN Agent - Usage Guide                      ║[/]");
        AnsiConsole.MarkupLine("[bold cyan]╚═══════════════════════════════════════════════════════════╝[/]");
        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine("[bold]Commands:[/]");
        AnsiConsole.MarkupLine("  [cyan]process <path>[/]          Process a photo or directory");
        AnsiConsole.MarkupLine("  [cyan]check-ollama[/]             Verify Ollama connection");
        AnsiConsole.MarkupLine("  [cyan]help[/]                     Show this message");
        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine("[bold]Options:[/]");
        AnsiConsole.MarkupLine("  [cyan]--mood <mood>[/]            Force a specific mood");
        AnsiConsole.MarkupLine("                             (Alpine, Tropical, Caribbean, Desert,");
        AnsiConsole.MarkupLine("                              Rainforest, Highland, Coastal, Urban)");
        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine("[bold]Examples:[/]");
        AnsiConsole.MarkupLine("  [cyan]SvetanAgent process C:\\photos[/]");
        AnsiConsole.MarkupLine("  [cyan]SvetanAgent process photo.jpg --mood Alpine[/]");
        AnsiConsole.MarkupLine("  [cyan]SvetanAgent check-ollama[/]");
        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine("[bold yellow]Prerequisites:[/]");
        AnsiConsole.MarkupLine("  1. [cyan]ollama serve[/] (running locally on port 11434)");
        AnsiConsole.MarkupLine("  2. [cyan]ollama pull mistral[/] (model downloaded)");
        AnsiConsole.WriteLine();
    }
}

