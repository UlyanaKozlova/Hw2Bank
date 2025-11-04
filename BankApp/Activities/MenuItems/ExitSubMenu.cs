using Activities;

namespace BankApp.Activities.MenuItems
{
    public class ExitSubMenu : IMenuItem
    {
        public string Title => "Вернуться назад.";

        public void Execute()
        {
            throw new MenuExitException();
        }
    }

    /// <summary>
    /// Класс исключения для выхода из вложенного меню.
    /// </summary>
    public class MenuExitException : Exception;
}