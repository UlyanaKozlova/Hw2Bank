using BankApp.Models;
using BankApp.WriteData.Interfaces;
using System.Globalization;

namespace BankApp.Activities.MenuItems.Analytics.Counters
{
    public abstract class Count(List<Operation> operations) : ICounter, IExportableAnalytics
    {
        public string Title => $"Аналитика - {ObjectType}.";
        public abstract string ObjectType { get; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        private const string DataFormat = "YYYY-MM-DD";

        public void Execute()
        {
            Calculate(SetDates(operations));
        }

        private List<Operation> SetDates(List<Operation> sessionOperations)
        {
            Console.Write($"Введите начальную дату периода (формат: {DataFormat}) или Enter для даты по умолчанию: ");
            string startInput = Console.ReadLine() ?? "";

            Console.Write($"Введите конечную дату периода (формат: {DataFormat}) или Enter для даты по умолчанию: ");
            string endInput = Console.ReadLine() ?? "";

            bool startDateValid = DateTime.TryParseExact(startInput, DataFormat,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime userStartDate);

            bool endDateValid = DateTime.TryParseExact(endInput, DataFormat,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime userEndDate);

            StartDate =
                (startDateValid && endDateValid && userStartDate < userEndDate) || (startDateValid && !endDateValid)
                    ? userStartDate
                    : operations.Min(op => op.Date).Date;
            EndDate = (startDateValid && endDateValid && userStartDate < userEndDate) ||
                      (!startDateValid && endDateValid)
                ? userEndDate
                : operations.Max(op => op.Date).Date;
            return sessionOperations
                .Where(operation => operation.Date.Date >= StartDate.Date && operation.Date.Date <= EndDate.Date)
                .ToList();
        }

        protected abstract void Calculate(List<Operation> periodOperations);
        public abstract void Accept(IWriter writer);
    }
}