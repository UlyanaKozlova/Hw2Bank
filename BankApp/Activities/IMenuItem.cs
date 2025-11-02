namespace Activities
{
    public interface IMenuItem
    {
        string Title { get; }
        void Execute();
    }
}