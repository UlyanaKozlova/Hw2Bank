using BankApp.Activities.MenuItems.Analytics;
using BankApp.Activities.MenuItems.Analytics.CertainAnalytics;
using BankApp.Activities.MenuItems.Analytics.Countings.CertainCountings;
using BankApp.Activities.MenuItems.Filters;
using DomainModel.Models;
using DomainModel.WriteData;

namespace BankApp.WriteData.CertainTypes
{
    public class YamlWriter : FileWriter, IWriter
    {
        public override string Type => "yaml";

        public override void Write(Category category)
        {
            StringBuilder.Append(StringBuilder.Length == 0 ? "- " : "\n- ");

            StringBuilder.Append($"id: {category.Id}\n");
            StringBuilder.Append($"  type: {category.Type}\n");
            StringBuilder.Append($"  name: {category.Name}");
        }

        public override void Write(Operation operation)
        {
            StringBuilder.Append(StringBuilder.Length == 0 ? "- " : "\n- ");
            StringBuilder.Append($"id: {operation.Id}\n" +
                                 $"  type: {operation.Type}\n" +
                                 $"  bank_account_id: {operation.BankAccountId.Id}\n" +
                                 $"  amount: {operation.Amount}\n" +
                                 $"  date: {operation.Date}\n" +
                                 $"  description: {operation.Description}\n" +
                                 $"  category_id: {operation.CategoryId.Id}");
        }

        public override void Write(BankAccount bankAccount)
        {
            StringBuilder.Append(StringBuilder.Length == 0 ? "- " : "\n- ");

            StringBuilder.Append($"id: {bankAccount.Id}\n");
            StringBuilder.Append($"  name: {bankAccount.Name}\n");
            StringBuilder.Append($"  balance: {bankAccount.Balance}");
        }

        public override void Write(CountProfit countProfit)
        {
            StringBuilder.Append(StringBuilder.Length == 0 ? "- " : "\n- ");

            StringBuilder.Append($"income: {countProfit.Income}\n");
            StringBuilder.Append($"  expense: {countProfit.Expense}\n");
            StringBuilder.Append($"  profit: {countProfit.Profit}");
        }

        public override void Write(CountByCategory countByCategory)
        {
            StringBuilder.Append(StringBuilder.Length == 0 ? "- " : "\n- ");

            StringBuilder.Append($"analytics_type: category_analysis\n");
            StringBuilder.Append($"  start_date: {countByCategory.StartDate:yyyy-MM-dd}\n");
            StringBuilder.Append($"  end_date: {countByCategory.EndDate:yyyy-MM-dd}\n");
            StringBuilder.Append($"  categories:\n");

            foreach (KeyValuePair<string, (double Income, double Expense, double Total)> category in countByCategory
                         .CategoryData)
            {
                StringBuilder.Append($"    - name: {category.Key}\n");
                StringBuilder.Append($"      income: {category.Value.Income:F2}\n");
                StringBuilder.Append($"      expense: {category.Value.Expense:F2}\n");
                StringBuilder.Append($"      total: {category.Value.Total:F2}\n");
            }
        }

        public override void Write(CountByBankAccount countByBankAccount)
        {
            StringBuilder.Append(StringBuilder.Length == 0 ? "- " : "\n- ");

            StringBuilder.Append($"analytics_type: bank_account_analysis\n");
            StringBuilder.Append($"  start_date: {countByBankAccount.StartDate:yyyy-MM-dd}\n");
            StringBuilder.Append($"  end_date: {countByBankAccount.EndDate:yyyy-MM-dd}\n");
            StringBuilder.Append($"  bank_accounts:\n");

            foreach (KeyValuePair<string, (double Income, double Expense, double Profit, int OperationCount)> account in
                     countByBankAccount.BankAccountData)
            {
                StringBuilder.Append($"    - name: {account.Key}\n");
                StringBuilder.Append($"      income: {account.Value.Income:F2}\n");
                StringBuilder.Append($"      expense: {account.Value.Expense:F2}\n");
                StringBuilder.Append($"      profit: {account.Value.Profit:F2}\n");
                StringBuilder.Append($"      operation_count: {account.Value.OperationCount}\n");
            }
        }

        public override void Write(Filter filter)
        {
            StringBuilder.Append(StringBuilder.Length == 0 ? "- " : "\n- ");

            StringBuilder.Append($"filter_type: operations\n");
            StringBuilder.Append($"  start_date: {filter.StartDate:yyyy-MM-dd}\n");
            StringBuilder.Append($"  end_date: {filter.EndDate:yyyy-MM-dd}\n");
            StringBuilder.Append($"  operations_count: {filter.FilteredOperations.Count}\n");
            StringBuilder.Append("  operations:\n");

            foreach (Operation operation in filter.FilteredOperations)
            {
                Write(operation);
            }
        }
    }
}