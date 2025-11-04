using BankApp.Activities;
using BankApp.Activities.MenuItems.Analytics.Countings;
using BankApp.Activities.MenuItems.Delete;
using BankApp.Activities.MenuItems.Edit;
using BankApp.Activities.MenuItems.Filters;
using BankApp.Activities.MenuItems.Read;
using BankApp.Activities.MenuItems.Write;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace BankApp
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            ServiceProvider serviceProvider = DependencyInjectionConfig.ConfigureServices();
            MainMenu mainMenu = serviceProvider.GetRequiredService<MainMenu>();
            mainMenu.ShowMainMenu();
        }
    }
}
// todo 
// {
//     "id": 1,
//     "type": 0,
//     "bank_account_id": {
//         "name": "Накопительный счет",
//         "balance": 200000.75,
//         "id": 3
//     },
//     "amount": 50000,
//     "date": "2024-01-15T00:00:00",
//     "description": "Зарплата за январь",
//     "category_id": {
//         "type": 0,
//         "name": "Зарплата\r",
//         "id": 3
//     }
// },