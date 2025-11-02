using Activities;

namespace BankApp.Activities.MenuItems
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