namespace BankApp.Activities.MenuItems
{
    /// <summary>
    ///     Интерфейс команды в соответствии с паттерном команда.
    ///     Каждая реализация представляет отдельную операцию банковского приложения.
    /// </summary>
    public interface IMenuItem
    {
        string Title { get; }

        void Execute();
    }
}