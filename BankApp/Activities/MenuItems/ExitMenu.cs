namespace Activities
{
    public class ExitMenu : IMenuItem
    {
        public string Title => "Завершить работу программы";

        public void Execute()
        {
            Environment.Exit(0);
        }
    }
}