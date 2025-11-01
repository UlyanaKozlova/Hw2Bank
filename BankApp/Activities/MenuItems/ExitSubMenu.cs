using BankApp.all;

namespace Activities
{
    public class ExitSubMenu : ICommand
    {
        public string Title => "Вернуться к меню.";

        public void Execute()
        {
            MainMenu.ShowMainMenu();
        }
    }
}