using BankApp.Activities.MenuItems.Analytics.CertainAnalytics;
using BankApp.Activities.MenuItems.Analytics.Countings.CertainCountings;
using BankApp.Activities.MenuItems.Filters;
using BankApp.Models;
using DomainModel.Models;
using DomainModel.WriteData;
using System.Text;

namespace BankApp.WriteData
{
    public abstract class Writer : IWriter
    {
        protected StringBuilder StringBuilder = new();
        public virtual string Name => $"Экспортировать в {Type}";
        public abstract string Type { get; }
        public abstract void Execute(List<IIdentifiable> storage);
        public abstract void Execute(IWritable obj);
        public abstract void Write(Category category);
        public abstract void Write(Operation operation);
        public abstract void Write(BankAccount bankAccount);
        
        public abstract void Write(CountProfit countProfit);
        public abstract void Write(CountByCategory countByCategory);
        public abstract void Write(CountByBankAccount countByBankAccount);

        public abstract void  Write(Filter filter); 
        public void Clear()
        {
            StringBuilder.Clear();
        }
    }
}