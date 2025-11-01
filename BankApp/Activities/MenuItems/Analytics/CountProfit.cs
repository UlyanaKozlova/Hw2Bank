using DomainModel.Models;
using DomainModel.WriteData;
using Type = DomainModel.Models.Type;

namespace Activities.MenuItems.Analytics
{
    public class CountProfit : ICommand,IWritable
    { 
        private readonly List<Operation> _operations;
        private readonly DateTime _startDate;
        private readonly DateTime _endDate;

        public CountProfit(List<Operation> operations)
        {
            _operations = operations;

        }

        public string Title => "Подсчет прибыли за период";
        public double Income { get; private set; }
        public double Expense { get; private set; }
        public double Profit { get; private set; }

        public void Execute()
        {
            List<Operation> periodOperations = _operations.ToList();
                Income= periodOperations
                .Where(operation => operation.Type == Type.Income)
                .Sum(operation => operation.Amount);

            Expense = periodOperations
                .Where(operation => operation.Type == Type.Expense)
                .Sum(operation => operation.Amount);

            Profit = Income - Expense;
        }

        public void Accept(IWriter writer)
        {
            writer.Write(this);
        }
    }
}