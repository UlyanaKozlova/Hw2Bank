namespace BankApp.Activities.MenuItems.Statistics
{
    /// <summary>
    ///     Декоратор для измерения времени выполнения операции.
    ///     Добавляет функциональность замера времени к существующим командам меню.
    /// </summary>
    public class CountTime(IMenuItem decoratedMenuItem) : IMenuItem
    {
        public string Title => decoratedMenuItem.Title + " с измерением времени";

        public void Execute()
        {
            DateTime start = DateTime.Now;
            decoratedMenuItem.Execute();
            DateTime end = DateTime.Now;
            TimeSpan duration = end - start;

            Console.WriteLine($"\nНачальное время: {start}\n" +
                              $"Конечное время: {end}\n" +
                              $"Длительность: {duration}");
        }
    }
}