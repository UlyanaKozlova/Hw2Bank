using DomainModel.Models;
using DomainModel.WriteData;
using Type = DomainModel.Models.Type;

namespace Activities.MenuItems.Analytics
{
    public class CountProfit : ICommand
    { 
        private readonly List<Operation> _operations;
        private readonly DateTime _startDate;
        private readonly DateTime _endDate;

        public CountProfit(List<Operation> operations, DateTime startDate, DateTime endDate)
        {
            _operations = operations;
            _startDate = startDate;
            _endDate = endDate;
        }

        public string Title => "Подсчет прибыли за период";
        public double Income { get; private set; }
        public double Expense { get; private set; }
        public double Profit { get; private set; }

        public void Execute()
        {
            List<Operation> periodOperations = _operations
                .Where(op => op.Date >= _startDate && op.Date <= _endDate)
                .ToList();
                Income= periodOperations
                .Where(operation => operation.Type == Type.Income)
                .Sum(operation => operation.Amount);

            Expense = periodOperations
                .Where(operation => operation.Type == Type.Expense)
                .Sum(operation => operation.Amount);

            Profit = Income - Expense;
        }
    }
}