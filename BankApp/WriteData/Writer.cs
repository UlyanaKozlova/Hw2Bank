using Activities.MenuItems.Analytics;
using BankApp.Models;
using DomainModel.Models;
using System.Text;

namespace DomainModel.WriteData
{
    public abstract class Writer : IWriter
    {
        protected readonly StringBuilder StringBuilder = new();
        public virtual string Name => "Write to " + Type;
        public abstract string Type { get; }

        public abstract void Execute(List<IIdentifiable> storage);

        public abstract void Write(Category category);
        public abstract void Write(Operation operation);
        public abstract void Write(BankAccount bankAccount);
        public abstract void Write(CountProfit countProfit);
    }
}