namespace Activities
{
    public class ExitMenu : ICommand
    {
        public string Title => "Завершить работу программы";

        public void Execute()
        {
            Environment.Exit(0);
        }
    }
}