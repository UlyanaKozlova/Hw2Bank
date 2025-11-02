using BankApp.Activities.MenuItems.Analytics;
using BankApp.Activities.MenuItems.Analytics.CertainAnalytics;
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

            StringBuilder.Append($"id: {operation.Id}\n");
            StringBuilder.Append($"  type: {operation.Type}\n");
            StringBuilder.Append($"  bank_account_id: {operation.BankAccountId.Id}\n");
            StringBuilder.Append($"  amount: {operation.Amount}\n");
            StringBuilder.Append($"  date: {operation.Date}\n");
            StringBuilder.Append($"  description: {operation.Description}\n");
            StringBuilder.Append($"  category_id: {operation.CategoryId.Id}");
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
        public override void Write(FilterOperations filterOperations)
        {
            StringBuilder.Append(StringBuilder.Length == 0 ? "- " : "\n- ");
            
            StringBuilder.Append($"filter_type: operations\n");
            StringBuilder.Append($"  start_date: {filterOperations.StartDate:yyyy-MM-dd}\n");
            StringBuilder.Append($"  end_date: {filterOperations.EndDate:yyyy-MM-dd}\n");
            StringBuilder.Append($"  operations_count: {filterOperations.FilteredOperations.Count}\n");
            StringBuilder.Append("  operations:\n");
            
            foreach (Operation operation in filterOperations.FilteredOperations)
            {
               Write(operation);
            }
        }
    }
}