using Activities.MenuItems.Analytics;
using BankApp.Models;
using DomainModel.Models;

namespace DomainModel.WriteData
{
    public class ConsoleWriter : Writer, IWriter
    {
        public override string Type => "Console";

        public override void Execute(List<IIdentifiable> storage)
        {
            foreach (IIdentifiable item in storage)
            {
                item.Accept(this);
            }

            Console.WriteLine(StringBuilder);
        }

        public override void Write(Category category)
        {
            StringBuilder.Append($"{category}\n");
        }

        public override void Write(Operation operation)
        {
            StringBuilder.Append($"{operation}\n");
        }

        public override void Write(BankAccount bankAccount)
        {
            StringBuilder.Append($"{bankAccount}\n");
        }

        public override void Write(CountProfit countProfit)
        {
            StringBuilder.Append($"profit{countProfit.Profit}\n");
        }
    }
}