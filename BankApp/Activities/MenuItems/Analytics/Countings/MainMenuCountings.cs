using Activities;
using BankApp.Activities.MenuItems.Analytics.Countings.Export;
using BankApp.Activities.MenuItems.Analytics.Export.CertainExports;

namespace BankApp.Activities.MenuItems.Analytics.Countings
{
    public class MainMenuCountings : IMenuItem
    {
        public string Title => "Аналитика.";

        public void Execute()
        {
            MenuExecutor.Start([
                new ExportProfit(),
                new ExportByCategory(),
                new ExportByBankAccount()
            ]);
        }
    }
}