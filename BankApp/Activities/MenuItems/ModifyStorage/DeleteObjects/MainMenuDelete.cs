using Activities;
using BankApp.Activities.MenuItems.Delete.CertainDeletes;

namespace BankApp.Activities.MenuItems.Delete
{
    public class MainMenuDelete:IMenuItem
    {
        public string Title => "Удаление объекта.";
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