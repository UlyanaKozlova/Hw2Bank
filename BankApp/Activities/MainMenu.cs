using Activities;
using BankApp.Activities.MenuItems;
using BankApp.Activities.MenuItems.Analytics;
using BankApp.Activities.MenuItems.Analytics.Countings;
using BankApp.Activities.MenuItems.Delete;
using BankApp.Activities.MenuItems.Edit;
using BankApp.Activities.MenuItems.Filters;
using BankApp.Activities.MenuItems.Read;
using BankApp.Activities.MenuItems.Write;

namespace BankApp.Activities
{
    public class MainMenu
    {
        public static void ShowMainMenu()
        {
            List<IMenuItem> mainMenuItems =
            [
                new ReadAllData(),
                new MainMenuReadData(),
                new MainMenuEdit(),
                new MainMenuDelete(),
                new MainMenuFilters(),
                new MainMenuCountings(),
                new MainMenuExportData(),
                new ExitMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}