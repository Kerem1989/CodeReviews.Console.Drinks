using Kerem.Drinks.Services;
using Spectre.Console;

namespace Kerem.Drinks ;

    public static class Program
    {
        public static async Task Main()
        {
            {
                AnsiConsole.Write(new FigletText("C# Bar"));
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
                            HttpClient client = new HttpClient();
                            Console.WriteLine(" ");
                            AnsiConsole.MarkupLine($"[bold blue]Please select a category:[/]");
                            CategoryApiService categoryApiService = new CategoryApiService(client);
                            await categoryApiService.CategoryApiCall();
                            string selectedCategory = Console.ReadLine() ?? " ";
                            client.Dispose();
                            if (int.TryParse(selectedCategory, out int selectedCategoryInt))
                            {
                                switch (selectedCategoryInt)
                                {
                                    case 1:
                                        AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                                        client = new HttpClient();
                                        DrinkByCategoryApiService drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                                        await drinkByCategoryApiService.GetDrinkAsync("Beer");
                                        client.Dispose();
                                        string selectedDrink = Console.ReadLine() ?? " ";
                                        client = new HttpClient();
                                        DrinkDetailsApiService drinkDetailsApiService = new DrinkDetailsApiService(client);
                                        await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                        client.Dispose();
                                        break;
                                    case 2:
                                        AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                                        client = new HttpClient();
                                        drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                                        await drinkByCategoryApiService.GetDrinkAsync("Cocktail");
                                        client.Dispose();
                                        selectedDrink = Console.ReadLine() ?? " ";
                                        client = new HttpClient();
                                        drinkDetailsApiService = new DrinkDetailsApiService(client);
                                        await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                        client.Dispose();                                        
                                        break;
                                    case 3:
                                        AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                                        client = new HttpClient();
                                        drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                                        await drinkByCategoryApiService.GetDrinkAsync("Cocoa");
                                        client.Dispose();
                                        selectedDrink = Console.ReadLine() ?? " ";
                                        client = new HttpClient();
                                        drinkDetailsApiService = new DrinkDetailsApiService(client);
                                        await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                        client.Dispose();                                        
                                        break;
                                    case 4:
                                        AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                                        client = new HttpClient();
                                        drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                                        await drinkByCategoryApiService.GetDrinkAsync("Coffee / Tea");
                                        client.Dispose();
                                        selectedDrink = Console.ReadLine() ?? " ";
                                        client = new HttpClient();
                                        drinkDetailsApiService = new DrinkDetailsApiService(client);
                                        await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                        client.Dispose();                                        
                                        break;
                                    case 5:
                                        AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                                        client = new HttpClient();
                                        drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                                        await drinkByCategoryApiService.GetDrinkAsync("Homemade Liqueur");
                                        client.Dispose();
                                        selectedDrink = Console.ReadLine() ?? " ";
                                        client = new HttpClient();
                                        drinkDetailsApiService = new DrinkDetailsApiService(client);
                                        await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                        client.Dispose();                                        
                                        break;
                                    case 6:
                                        AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                                        client = new HttpClient();
                                        drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                                        await drinkByCategoryApiService.GetDrinkAsync("Ordinary Drink");
                                        client.Dispose();
                                        selectedDrink = Console.ReadLine() ?? " ";
                                        client = new HttpClient();
                                        drinkDetailsApiService = new DrinkDetailsApiService(client);
                                        await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                        client.Dispose();                                        
                                        break;
                                    case 7:
                                        AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                                        client = new HttpClient();
                                        drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                                        await drinkByCategoryApiService.GetDrinkAsync("Other / Unknown");
                                        client.Dispose();
                                        selectedDrink = Console.ReadLine() ?? " ";
                                        client = new HttpClient();
                                        drinkDetailsApiService = new DrinkDetailsApiService(client);
                                        await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                        client.Dispose();                                        
                                        break;
                                    case 8:
                                        AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                                        client = new HttpClient();
                                        drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                                        await drinkByCategoryApiService.GetDrinkAsync("Punch / Party Drink");
                                        client.Dispose();
                                        selectedDrink = Console.ReadLine() ?? " ";
                                        client = new HttpClient();
                                        drinkDetailsApiService = new DrinkDetailsApiService(client);
                                        await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                        client.Dispose();                                        
                                        break;
                                    case 9:
                                        AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                                        client = new HttpClient();
                                        drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                                        await drinkByCategoryApiService.GetDrinkAsync("Shake");
                                        client.Dispose();
                                        selectedDrink = Console.ReadLine() ?? " ";
                                        client = new HttpClient();
                                        drinkDetailsApiService = new DrinkDetailsApiService(client);
                                        await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                        client.Dispose();                                        
                                        break;
                                    case 10:
                                        AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                                        client = new HttpClient();
                                        drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                                        await drinkByCategoryApiService.GetDrinkAsync("Shot");
                                        client.Dispose();
                                        selectedDrink = Console.ReadLine() ?? " ";
                                        client = new HttpClient();
                                        drinkDetailsApiService = new DrinkDetailsApiService(client);
                                        await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                        client.Dispose();                                        
                                        break;
                                    case 11:
                                        AnsiConsole.MarkupLine($"[bold blue]Please select a drink:[/]");
                                        client = new HttpClient();
                                        drinkByCategoryApiService = new DrinkByCategoryApiService(client);
                                        await drinkByCategoryApiService.GetDrinkAsync("Soft Drink");
                                        client.Dispose();
                                        selectedDrink = Console.ReadLine() ?? " ";
                                        client = new HttpClient();
                                        drinkDetailsApiService = new DrinkDetailsApiService(client);
                                        await drinkDetailsApiService.GetDrinkDetailsAsync(selectedDrink);
                                        client.Dispose();                                        
                                        break;
                                    default:
                                        
                                        AnsiConsole.MarkupLine($"[red]The number of selected category is invalid.[/]");
                                        break;
                                }
                            }
                            else
                            {
                                AnsiConsole.MarkupLine($"[red]Your selection is not a number[/]");
                            }
                            break;
                    }
                }
            }
        }
    }