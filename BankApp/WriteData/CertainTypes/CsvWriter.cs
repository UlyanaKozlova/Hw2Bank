using BankApp.Activities.MenuItems.Analytics.CertainAnalytics;
using BankApp.Activities.MenuItems.Analytics.Countings.CertainCountings;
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

        public override void Write(CountByCategory countByCategory)
        {
            if (StringBuilder.Length == 0)
            {
                StringBuilder.Append("type,start_date,end_date,category,income,expense,total\n");
            }

            foreach (KeyValuePair<string, (double Income, double Expense, double Total)> category in countByCategory.CategoryData)
            {
                StringBuilder.Append(
                    $"CategoryAnalysis,{countByCategory.StartDate:yyyy-MM-dd},{countByCategory.EndDate:yyyy-MM-dd}," +
                    $"{category.Key},{category.Value.Income:F2},{category.Value.Expense:F2},{category.Value.Total:F2}\n");
            }
        }

        public override void Write(CountByBankAccount countByBankAccount)
        {
            if (StringBuilder.Length == 0)
            {
                StringBuilder.Append("type,start_date,end_date,bank_account,income,expense,profit,operation_count\n");
            }

            foreach (KeyValuePair<string, (double Income, double Expense, double Profit, int OperationCount)> account in countByBankAccount.BankAccountData)
            {
                StringBuilder.Append(
                    $"BankAccountAnalysis,{countByBankAccount.StartDate:yyyy-MM-dd},{countByBankAccount.EndDate:yyyy-MM-dd}," +
                    $"{account.Key},{account.Value.Income:F2},{account.Value.Expense:F2},{account.Value.Profit:F2},{account.Value.OperationCount}\n");
            }
        }

        public override void Write(Filter filter)
        {
            StringBuilder.Append(
                $"Filter,{filter.StartDate:yyyy-MM-dd},{filter.EndDate:yyyy-MM-dd},{filter.FilteredOperations.Count}\n");

            foreach (Operation operation in filter.FilteredOperations)
            {
                Write(operation);
            }
        }
    }
}