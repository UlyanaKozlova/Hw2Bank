using Activities;
using BankApp.Activities.MenuItems.Delete.CertainDeletes;

namespace BankApp.Activities.MenuItems
{
    public class MainMenuDelete:IMenuItem
    {
        public string Title => "Удалить объект.";
        public void Execute()
        {
            List<IMenuItem> mainMenuItems =
            [
                new DeleteICategory(),
                new DeleteIBankAccount(),
                new DeleteIOperation(),
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}