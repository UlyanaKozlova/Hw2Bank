using Activities;
using BankApp.Activities.MenuItems.Analytics.Countings.Export;
using BankApp.Activities.MenuItems.Analytics.Export.CertainExports;

namespace BankApp.Activities.MenuItems.Analytics.Countings
{
    public class MainMenuCountings:IMenuItem
    {
        public string Title => "Экспортировать аналитику.";
        public void Execute()
        {
            List<IMenuItem> mainMenuItems =
            [
                new ExportProfit(),  
                new ExportByCategory(),
                new ExportByBankAccount(),
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}