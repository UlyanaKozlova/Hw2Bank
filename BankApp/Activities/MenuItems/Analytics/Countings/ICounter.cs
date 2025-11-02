using Activities;

namespace BankApp.Activities.MenuItems.Analytics
{
    public interface ICounter:IMenuItem
    {
        string ObjectType { get; }
    }
}