using BankApp.Activities.MenuItems.Analytics;
using BankApp.Activities.MenuItems.Analytics.CertainAnalytics;
using BankApp.Activities.MenuItems.Filters;
using DomainModel.Models;
using DomainModel.WriteData;

namespace BankApp.WriteData.CertainTypes
{
    public class CsvWriter : FileWriter, IWriter
    {
        public override string Type => "csv";


        public override void Write(Category category)
        {
            if (StringBuilder.Length == 0)
            {
                StringBuilder.Append("id,type,name\n");
            }

            StringBuilder.Append($"{category.Id},{category.Type},{category.Name}\n");
        }

        public override void Write(Operation operation)
        {
            if (StringBuilder.Length == 0)
            {
                StringBuilder.Append("id,type,bank_account_id,amount,date,description,category_id\n");
            }

            StringBuilder.Append(
                $"{operation.Id},{operation.Type},{operation.BankAccountId.Id},{operation.Amount},{operation.Date},{operation.Description},{operation.CategoryId.Id}\n");
        }

        public override void Write(BankAccount bankAccount)
        {
            if (StringBuilder.Length == 0)
            {
                StringBuilder.Append("id,name,balance\n");
            }

            StringBuilder.Append($"{bankAccount.Id},{bankAccount.Name},{bankAccount.Balance}\n");
        }

        public override void Write(CountProfit countProfit)
        {
            if (StringBuilder.Length == 0)
            {
                StringBuilder.Append("type,start_date,end_date,income,expense,profit\n");
            }

            StringBuilder.Append(
                $"Profit,{countProfit.StartDate:yyyy-MM-dd},{countProfit.EndDate:yyyy-MM-dd}," +
                $"{countProfit.Income:F2},{countProfit.Expense:F2},{countProfit.Profit:F2}\n");
        }

        public override void Write(FilterOperations filterOperations)
        {
            StringBuilder.Append(
                $"Filter,{filterOperations.StartDate:yyyy-MM-dd},{filterOperations.EndDate:yyyy-MM-dd},{filterOperations.FilteredOperations.Count}\n");

            foreach (Operation operation in filterOperations.FilteredOperations)
            {
                Write(operation);
            }
        }
    }
}