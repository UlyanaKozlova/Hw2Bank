using Activities;
using BankApp.Activities.MenuItems.Analytics.Countings.Export;
using BankApp.Activities.MenuItems.Analytics.Export.CertainExports;
using BankApp.Services;

namespace BankApp.Activities.MenuItems.Analytics.Countings
{
    public class MainMenuCountings (IOperationService operationService): IMenuItem
    {
        public string Title => "Аналитика.";

        public void Execute()
        {
            MenuExecutor.Start([
                new ExportProfit(operationService),
                new ExportByCategory(operationService),
                new ExportByBankAccount(operationService)
            ]);
        }
    }
}