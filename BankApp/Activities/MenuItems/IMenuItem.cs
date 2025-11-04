namespace BankApp.Activities.MenuItems
{
    public interface IMenuItem
    {
        string Title { get; }
        void Execute();
    }
}