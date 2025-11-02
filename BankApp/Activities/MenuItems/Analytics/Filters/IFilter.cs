using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Filters
{
    public interface IFilter
    {
        string Name { get; }
        List<Operation> Filter(List<Operation> operations);
        void RequestFilterParameters();
        void Reset(); 
    }
}