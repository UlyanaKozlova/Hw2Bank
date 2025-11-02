using DomainModel.Models;
using DomainModel.WriteData;
using Type = DomainModel.Models.Type;

namespace BankApp.Activities.MenuItems.Analytics.Countings.CertainCountings
{
    public class CountByBankAccount(List<Operation> operations) : Count(operations), IExportableAnalytics
    {
        public override string ObjectType => "анализ по банковским счетам за период";

        public Dictionary<string, (double Income, double Expense, double Profit, int OperationCount)> BankAccountData
        {
            get;
            private set;
        } = new();

        protected override void Calculate(List<Operation> periodOperations)
        {
            BankAccountData = periodOperations
                .GroupBy(op => op.BankAccountId.Name)
                .ToDictionary(
                    g => g.Key,
                    g => (
                        Income: g.Where(op => op.Type == Type.Income).Sum(op => op.Amount),
                        Expense: g.Where(op => op.Type == Type.Expense).Sum(op => op.Amount),
                        Profit: g.Where(op => op.Type == Type.Income).Sum(op => op.Amount) -
                                g.Where(op => op.Type == Type.Expense).Sum(op => op.Amount),
                        OperationCount: g.Count()
                    )
                );
        }

        public override void Accept(IWriter writer)
        {
            writer.Write(this);
        }

        public override string ToString()
        {
            string result = $"\n{Title}\n" +
                            $"Период: {StartDate:yyyy-MM-dd} - {EndDate:yyyy-MM-dd}\n\n";

            return BankAccountData.Aggregate(result,
                (current, account) => current + $"Счет: {account.Key}\n" + $"  Доходы: {account.Value.Income:F2}\n" +
                                      $"  Расходы: {account.Value.Expense:F2}\n" +
                                      $"  Прибыль: {account.Value.Profit:F2}\n" +
                                      $"  Количество операций: {account.Value.OperationCount}\n\n");
        }
    }
}