using BankApp.Activities.MenuItems.Analytics.Counters.Export;
using BankApp.Services.OperationsService;

namespace BankApp.Activities.MenuItems.Analytics.Counters
{
    public class MainMenuCounters(
        IOperationService operationService,
        ExportProfit exportProfit,
        ExportByCategory exportByCategory,
        ExportByBankAccount exportByBankAccount) : IMenuItem
    {
        public string Title => "Аналитика.";

        public void Execute()
        {
            if (operationService.IsNotEmpty())
            {
                MenuExecutor.Start([
                    exportProfit,
                    exportByCategory,
                    exportByBankAccount
                ]);
            }
            else
            {
                Console.WriteLine("Список  пуст!");
            }
        }
    }
}