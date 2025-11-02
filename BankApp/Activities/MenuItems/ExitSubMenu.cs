using BankApp.Activities;
using BankApp.all;

namespace Activities
{
    public class ExitSubMenu : IMenuItem
    {
        public string Title => "Вернуться к меню.";

        public void Execute()
        {
            MainMenu.ShowMainMenu();
        }
    }
}