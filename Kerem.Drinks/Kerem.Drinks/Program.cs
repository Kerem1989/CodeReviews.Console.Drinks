using Kerem.Drinks;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

public class Program
{
    public static async Task Main()
    {
        {
            HttpClient client = new HttpClient();
            AnsiConsole.Write(new FigletText("Kyber Restaurant"));
            while (true)
            {
                string choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Please select an [bold steelblue]option[/]:")
                        .AddChoices(
                            "1. Drinks Menu",
                            "2. Exit"));

                switch (choice[0])
                {
                    case '1':
                        Console.WriteLine(" ");
                        AnsiConsole.MarkupLine($"[bold blue]Please select a category:[/]");
                        CategoryApiService categoryApiService = new CategoryApiService(client);
                        await categoryApiService.CategoryApiCall();
                        break;
                    case '2':
                        AnsiConsole.MarkupLine("[bold green]Goodbye![/]");
                        return;
                }
            }
        }

    }
}




