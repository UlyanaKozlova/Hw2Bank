using Activities.MenuItems.Analytics;
using BankApp.Models;
using DomainModel.Models;

namespace DomainModel.WriteData
{
    public interface IWriter
    {
        string Name { get; }
        string Type { get; }
        void Execute(List<IIdentifiable> storage);
        void Write(Category category);
        void Write(Operation operation);
        void Write(BankAccount bankAccount);
        void Write (CountProfit countProfit);
    }
}