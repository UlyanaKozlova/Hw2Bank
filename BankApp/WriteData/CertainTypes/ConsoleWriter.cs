using BankApp.Activities.MenuItems.Analytics;
using BankApp.Activities.MenuItems.Analytics.CertainAnalytics;
using BankApp.Activities.MenuItems.Analytics.Countings.CertainCountings;
using BankApp.Activities.MenuItems.Filters;
using BankApp.Models;
using DomainModel.Models;
using DomainModel.WriteData;
using System.Text;

namespace BankApp.WriteData.CertainTypes
{
    public class ConsoleWriter : Writer, IWriter
    {
        public override string Type => "консоль";

        public override void Execute(List<IIdentifiable> storage)
        {
            foreach (IIdentifiable item in storage)
            {
                item.Accept(this);
            }

            Console.WriteLine(StringBuilder);
            StringBuilder = new StringBuilder();
        }

        public override void Execute(IWritable obj)
        {
            obj.Accept(this);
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
            StringBuilder.Append($"{countProfit}\n");
        }
        public override void Write(CountByCategory countByCategory)
        {
            StringBuilder.Append($"{countByCategory}\n");
        }

        public override void Write(CountByBankAccount countByBankAccount)
        {
            StringBuilder.Append($"{countByBankAccount}\n");
        }
        
        
        
        public override void Write(Filter filter)
        {
            StringBuilder.Append(filter);
            StringBuilder.Append("\n\nОтфильтрованные операции:\n");
            
            foreach (Operation operation in filter.FilteredOperations)
            {
                Write(operation);
            }
        }
    }
}