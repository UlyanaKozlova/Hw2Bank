namespace Activities
{
    public class CountTime(IMenuItem previousMenuItems) : IMenuItem
    {
        public string Title => "Засечь время выполнения предыдущих операций.";

        public void Execute()
        {
            DateTime start = DateTime.Now;
            previousMenuItems.Execute();
            DateTime end = DateTime.Now;
            TimeSpan duration = end - start;

            Console.WriteLine($"Start time: {start}\n" +
                              $"End time: {end}\n" +
                              $"Duration: {duration}");
        }
    }
}