using Activities;
using Activities.MenuItems.Analytics;
using BankApp.all.MenuItems.Read;
using BankApp.all.MenuItems.Read.CertainTypes;
using BankApp.all.MenuItems.Write;
using DomainModel.Storages;

namespace BankApp.all
{
    public class MainMenu
    {
        public static void ShowMainMenu()
        {
            List<ICommand> mainMenuItems =
            [
                new ReadAll(),
                new ChooseReadType(),
                new ChooseWriteType(),
                new CountProfit(OperationsStorage.Storage),
                new ExitMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}