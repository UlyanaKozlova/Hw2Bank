using BankApp.Activities.MenuItems.Analytics;
using BankApp.Activities.MenuItems.Analytics.CertainAnalytics;
using BankApp.Activities.MenuItems.Analytics.Countings.CertainCountings;
using BankApp.Activities.MenuItems.Filters;
using BankApp.Models;
using DomainModel.Models;

namespace DomainModel.WriteData
{
    public interface IWriter
    {
        string Name { get; }
        string Type { get; }
        
        void Execute(List<IIdentifiable> storage);
        void Execute(IWritable obj);
        void Write(Category category);
        void Write(Operation operation);
        void Write(BankAccount bankAccount);
        
        void Write (CountProfit countProfit);
        void Write(CountByCategory countByCategory);
        void Write(CountByBankAccount countByBankAccount);
        
        void Write(Filter filter); 
    }
}