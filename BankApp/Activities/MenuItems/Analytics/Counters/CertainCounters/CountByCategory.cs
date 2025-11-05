using BankApp.Models;
using BankApp.WriteData.Interfaces;
using Type = BankApp.Models.Type;

namespace BankApp.Activities.MenuItems.Analytics.Counters.CertainCounters
{
    public class CountByCategory(List<Operation> operations) : Count(operations), IExportableAnalytics
    {
        public Dictionary<string, (double Income, double Expense, double Total)> CategoryData { get; private set; } =
            new();

        public override string ObjectType => "анализ по категориям за период";

        public override void Accept(IWriter writer)
        {
            writer.Write(this);
        }

        protected override void Calculate(List<Operation> periodOperations)
        {
            CategoryData = periodOperations
                .GroupBy(op => op.CategoryId.Name)
                .ToDictionary(
                    g => g.Key,
                    g => (
                        Income: g.Where(op => op.Type == Type.Income).Sum(op => op.Amount),
                        Expense: g.Where(op => op.Type == Type.Expense).Sum(op => op.Amount),
                        Total: g.Sum(op => op.Type == Type.Income ? op.Amount : -op.Amount)
                    )
                );
        }

        public override string ToString()
        {
            string result = $"\n{Title}\n" +
                            $"Период: {StartDate:yyyy-MM-dd} - {EndDate:yyyy-MM-dd}\n\n";

            return CategoryData.Aggregate(result,
                (current, category) => current + $"Категория: {category.Key}\n" +
                                       $"  Доходы: {category.Value.Income:F2}\n" +
                                       $"  Расходы: {category.Value.Expense:F2}\n" +
                                       $"  Итог: {category.Value.Total:F2}\n\n");
        }
    }
}