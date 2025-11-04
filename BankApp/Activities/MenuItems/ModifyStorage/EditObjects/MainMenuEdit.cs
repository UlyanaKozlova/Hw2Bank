using Activities;
using BankApp.Activities.MenuItems.Edit.CertainEdits;

namespace BankApp.Activities.MenuItems.Edit
{
    public class MainMenuEdit : IMenuItem
    {
        public string Title => "Редактирование объекта.";

        public void Execute()
        {
            MenuExecutor.Start([
                new EditCategory(),
                new EditBankAccount(),
                new EditOperation()
            ], true);
        }
    }
}