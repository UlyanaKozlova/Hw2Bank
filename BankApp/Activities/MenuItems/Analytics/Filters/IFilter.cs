using BankApp.Models;

namespace BankApp.Activities.MenuItems.Analytics.Filters
{
    public interface IFilter
    {
        string Name { get; }
        List<Operation> Filter(List<Operation> operations);
        void GetFilterChoice();
        void Reset();
    }
}