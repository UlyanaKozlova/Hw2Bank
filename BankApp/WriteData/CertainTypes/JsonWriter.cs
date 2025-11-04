using BankApp.Activities.MenuItems.Analytics;
using BankApp.Activities.MenuItems.Analytics.CertainAnalytics;
using BankApp.Activities.MenuItems.Analytics.Countings.CertainCountings;
using BankApp.Activities.MenuItems.Filters;
using BankApp.Models;
using DomainModel.Models;
using DomainModel.WriteData;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace BankApp.WriteData.CertainTypes
{
    public class JsonWriter : FileWriter, IWriter
    {
        private readonly List<object> _data = [];
        public override string Type => "json";

        public override void Write(Category category)
        {
            _data.Add(new { id = category.Id, type = category.Type, name = category.Name });
        }

        public override void Write(Operation operation)
        {
            _data.Add(new
            {
                id = operation.Id,
                type = operation.Type,
                bank_account_id = operation.BankAccountId.Id,
                amount = operation.Amount,
                date = operation.Date,
                description = operation.Description,
                category_id = operation.CategoryId.Id
            });
        }

        public override void Write(BankAccount bankAccount)
        {
            _data.Add(new { id = bankAccount.Id, name = bankAccount.Name, balance = bankAccount.Balance });
        }
        public override void Execute(IWritable obj)
        {
            _data.Clear();
            obj.Accept(this); 

            JsonSerializerOptions options = new()
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            StringBuilder.Append(JsonSerializer.Serialize(_data, options));
            SaveToFile(GetFileName());
            StringBuilder = new StringBuilder();
        }
        public override void Write(CountProfit countProfit)
        {
            _data.Add(new
            {
                type = "profit_analysis",
                start_date = countProfit.StartDate.ToString("yyyy-MM-dd"),
                end_date = countProfit.EndDate.ToString("yyyy-MM-dd"),
                income = countProfit.Income,
                expense = countProfit.Expense,
                profit = countProfit.Profit,
                analytics_type = countProfit.ObjectType
            });
        }

        public override void Write(CountByCategory countByCategory)
        {
            var categoryAnalysis = new
            {
                type = "category_analysis",
                start_date = countByCategory.StartDate.ToString("yyyy-MM-dd"),
                end_date = countByCategory.EndDate.ToString("yyyy-MM-dd"),
                analytics_type = countByCategory.ObjectType,
                categories = countByCategory.CategoryData.Select(c => new
                {
                    category_name = c.Key,
                    income = c.Value.Income,
                    expense = c.Value.Expense,
                    total = c.Value.Total
                })
            };
            _data.Add(categoryAnalysis);
        }

        public override void Write(CountByBankAccount countByBankAccount)
        {
            var bankAccountAnalysis = new
            {
                type = "bank_account_analysis",
                start_date = countByBankAccount.StartDate.ToString("yyyy-MM-dd"),
                end_date = countByBankAccount.EndDate.ToString("yyyy-MM-dd"),
                analytics_type = countByBankAccount.ObjectType,
                bank_accounts = countByBankAccount.BankAccountData.Select(a => new
                {
                    account_name = a.Key,
                    income = a.Value.Income,
                    expense = a.Value.Expense,
                    profit = a.Value.Profit,
                    operation_count = a.Value.OperationCount
                })
            };
            _data.Add(bankAccountAnalysis);
        }

        public override void Write(Filter filter)
        {
            var filterInfo = new
            {
                type = "filtered_operations",
                start_date = filter.StartDate,
                end_date = filter.EndDate,
                operations_count = filter.FilteredOperations.Count,
                operations = filter.FilteredOperations.Select(op => new
                {
                    id = op.Id,
                    type = op.Type,
                    bank_account_id = op.BankAccountId.Id,
                    amount = op.Amount,
                    date = op.Date,
                    description = op.Description,
                    category_id = op.CategoryId.Id
                })
            };

            _data.Add(filterInfo);
        }

        public override void Execute(List<IIdentifiable> storage)
        {
            _data.Clear();
            foreach (IIdentifiable item in storage)
            {
                item.Accept(this);
            }

            JsonSerializerOptions options = new()
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            StringBuilder.Append(JsonSerializer.Serialize(_data, options));
            SaveToFile(GetFileName());
            StringBuilder = new StringBuilder();
        }
    }
}