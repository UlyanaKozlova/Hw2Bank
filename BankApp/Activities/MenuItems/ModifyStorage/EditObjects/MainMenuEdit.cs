using Activities;
using BankApp.Activities.MenuItems.Edit.CertainEdits;

namespace BankApp.Activities.MenuItems.Edit
{
    public class MainMenuEdit:IMenuItem
    {
        public string Title => "Редактирование объекта.";
        public void Execute()
        {
            List<IMenuItem> mainMenuItems =
            [
                new EditCategory(),
                new EditBankAccount(),
                new EditOperation(),
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}