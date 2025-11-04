using BankApp.Models;
using BankApp.WriteData.Interfaces;
using Type = BankApp.Models.Type;

namespace BankApp.Activities.MenuItems.Analytics.Counters.CertainCounters
{
    public class CountProfit(List<Operation> operations) : Count(operations), IExportableAnalytics
    {
        public override string ObjectType => "подсчет прибыли за период";
        public double Income { get; private set; }
        public double Expense { get; private set; }
        public double Profit { get; private set; }

        protected override void Calculate(List<Operation> periodOperations)
        {
            Income = periodOperations.Where(op => op.Type == Type.Income).Sum(op => op.Amount);
            Expense = periodOperations.Where(op => op.Type == Type.Expense).Sum(op => op.Amount);
            Profit = Income - Expense;
        }

        public override void Accept(IWriter writer)
        {
            writer.Write(this);
        }

        public override string ToString()
        {
            return $"\n{Title}\n" +
                   $"Период: {StartDate:yyyy-MM-dd} - {EndDate:yyyy-MM-dd}\n" +
                   $"Доходы: {Income:F2}, Расходы: {Expense:F2}, Прибыль: {Profit:F2}";
        }
    }
}