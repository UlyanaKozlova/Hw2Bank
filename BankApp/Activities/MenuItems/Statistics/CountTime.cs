namespace Activities
{
    public class CountTime(ICommand previousCommands) : ICommand
    {
        public string Title => "Засечь время выполнения предыдущих операций.";

        public void Execute()
        {
            DateTime start = DateTime.Now;
            previousCommands.Execute();
            DateTime end = DateTime.Now;
            TimeSpan duration = end - start;

            Console.WriteLine($"Start time: {start}\n" +
                              $"End time: {end}\n" +
                              $"Duration: {duration}");
        }
    }
}