using Activities;
using BankApp.Activities.MenuItems.Delete.CertainDeletes;

namespace BankApp.Activities.MenuItems.Delete
{
    public class MainMenuDelete : IMenuItem
    {
        public string Title => "Удаление объекта.";

        public void Execute()
        {
            MenuExecutor.Start([
                new DeleteICategory(),
                new DeleteIBankAccount(),
                new DeleteIOperation()
            ], true);
        }
    }
}