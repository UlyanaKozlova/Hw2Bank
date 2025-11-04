namespace BankApp.Activities.MenuItems.Statistics
{
    public class CountTime(IMenuItem decoratedMenuItem) : IMenuItem
    {
        public string Title => decoratedMenuItem.Title + " с измерением времени";

        public void Execute()
        {
            DateTime start = DateTime.Now;
            decoratedMenuItem.Execute();
            DateTime end = DateTime.Now;
            TimeSpan duration = end - start;

            Console.WriteLine($"\nStart time: {start}\n" +
                              $"End time: {end}\n" +
                              $"Duration: {duration}");
        }
    }
}