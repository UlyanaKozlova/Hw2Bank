using Activities;
using BankApp.Activities.MenuItems.Analytics.Export.CertainExports;

namespace BankApp.Activities.MenuItems.Analytics
{
    public class MainMenuAnalytics:IMenuItem
    {
        public string Title => "Экспортировать аналитику.";
        public void Execute()
        {
            List<IMenuItem> mainMenuItems =
            [
                new ExportProfit(),                   
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}