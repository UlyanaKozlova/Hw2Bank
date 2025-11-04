using BankApp.Activities.MenuItems.Analytics.Counters.Export;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.Analytics.Counters
{
    public class MainMenuCountings(IOperationService operationService) : IMenuItem
    {
        public string Title => "Аналитика.";

        public void Execute()
        {
            if (operationService.IsNotEmpty())
            {
                MenuExecutor.Start([
                    new ExportProfit(operationService),
                    new ExportByCategory(operationService),
                    new ExportByBankAccount(operationService)
                ]);
            }
            else
            {
                Console.WriteLine("Список  пуст!");
            }
        }
    }
}