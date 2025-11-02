using Activities;
using BankApp.Activities.MenuItems.Analytics;
using BankApp.Activities.MenuItems.Filters;
using BankApp.Activities.MenuItems.Read;
using BankApp.Activities.MenuItems.Write;
using BankApp.all.MenuItems.Write;

namespace BankApp.Activities
{
    public class MainMenu
    {
        public static void ShowMainMenu()
        {
            List<IMenuItem> mainMenuItems =
            [
                new ReadAllData(),
                new MainMenuReadDate(),
                new MainMenuFilters(),
                new WriteObjectsChooseType(),
                new MainMenuAnalytics(),
                new ExitMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}