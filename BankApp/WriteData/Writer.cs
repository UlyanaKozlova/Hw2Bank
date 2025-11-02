using BankApp.Activities.MenuItems.Analytics;
using BankApp.Activities.MenuItems.Analytics.CertainAnalytics;
using BankApp.Activities.MenuItems.Filters;
using BankApp.Models;
using DomainModel.Models;
using System.Text;

namespace DomainModel.WriteData
{
    public abstract class Writer : IWriter
    {
        protected StringBuilder StringBuilder = new();
        public virtual string Name => "Write to " + Type;
        public abstract string Type { get; }

        public virtual void Clear()
        {
            StringBuilder.Clear();
        }

        public abstract void Execute(List<IIdentifiable> storage);
        public abstract void Execute(IWritable obj);
        public abstract void Write(Category category);
        public abstract void Write(Operation operation);
        public abstract void Write(BankAccount bankAccount);
        public abstract void Write(CountProfit countProfit);
        public abstract void  Write(FilterOperations filterOperations); 
    }
}