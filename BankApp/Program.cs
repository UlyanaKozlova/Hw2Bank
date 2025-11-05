using BankApp.Activities;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace BankApp
{
    internal class Program
    {
        private static void Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            ServiceProvider serviceProvider = DependencyInjectionConfig.ConfigureServices();
            MainMenu mainMenu = serviceProvider.GetRequiredService<MainMenu>();

            mainMenu.ShowMainMenu();
        }
    }
}