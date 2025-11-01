namespace Activities
{
    public interface ICommand
    {
        string Title { get; }
        void Execute();
    }
}