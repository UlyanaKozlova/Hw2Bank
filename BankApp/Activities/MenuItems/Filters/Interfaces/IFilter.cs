using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Filters.Interfaces
{
    public interface IFilter
    {
        string Name { get; }
        List<Operation> Filter(List<Operation> operations);
        void RequestFilterParameters();
        void Reset(); 
    }
}