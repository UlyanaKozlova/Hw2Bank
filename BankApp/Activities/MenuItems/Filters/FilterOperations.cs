using Activities;
using BankApp.Activities.MenuItems.Filters.Export.CertainExports;
using BankApp.Activities.MenuItems.Filters.Interfaces;
using DomainModel.Models;
using DomainModel.WriteData;
using System.Globalization;

namespace BankApp.Activities.MenuItems.Filters
{
    public class FilterOperations: IMenuItem, IExportableFilteredData
    {
        public string Title => $"Фильтрация - {string.Join(" + ", _strategies.Select(s => s.Name))}";
        private readonly List<Operation> _operations;
        private readonly List<IFilter> _strategies = new();
        
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public List<Operation> FilteredOperations { get; private set; } = new();

        public FilterOperations(List<Operation> operations, params IFilter[] strategies)
        {
            _operations = operations;
            _strategies.AddRange(strategies);
        }

        public void Execute()
        {
            Reset();
            SetDates();
            
            foreach (IFilter strategy in _strategies)
            {
                strategy.RequestFilterParameters();
            }

            ApplyFilters();
            ShowExportMenu();
        }
        private void Reset()
        {
            StartDate = default;
            EndDate = default;
            FilteredOperations.Clear();
        
            foreach (IFilter strategy in _strategies)
            {
                strategy.Reset();
            }
        }
        private void ShowExportMenu()
        {
            List<IMenuItem> exportMenuItems =
            [
                new ExportFilteredOperations(this),
                new ExitSubMenu()
            ];
        
            Menu exportMenu = new(exportMenuItems);
            exportMenu.Show();
        }
        private void SetDates()
        {
            Console.Write("Введите начальную дату периода (формат: YYYY-MM-DD) или Enter для даты по умолчанию: ");
            string startInput = Console.ReadLine() ?? "";

            Console.Write("Введите конечную дату периода (формат: YYYY-MM-DD) или Enter для даты по умолчанию: ");
            string endInput = Console.ReadLine() ?? "";

            bool startDateValid = DateTime.TryParseExact(startInput, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime userStartDate);

            bool endDateValid = DateTime.TryParseExact(endInput, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime userEndDate);

            StartDate = (startDateValid && endDateValid && userStartDate < userEndDate) || (startDateValid && !endDateValid)
                ? userStartDate
                : _operations.Min(op => op.Date).Date;
                
            EndDate = (startDateValid && endDateValid && userStartDate < userEndDate) || (!startDateValid && endDateValid)
                ? userEndDate
                : _operations.Max(op => op.Date).Date;

            Console.WriteLine($"Период: {StartDate:yyyy-MM-dd} - {EndDate:yyyy-MM-dd}");
        }

        private void ApplyFilters()
        {
            List<Operation> periodOperations = _operations
                .Where(operation => operation.Date.Date >= StartDate.Date && operation.Date.Date <= EndDate.Date)
                .ToList();

            FilteredOperations = periodOperations;
            foreach (IFilter strategy in _strategies)
            {
                FilteredOperations = strategy.Filter(FilteredOperations);
            }

            Console.WriteLine($"\nНайдено операций: {FilteredOperations.Count}");
        }
        public void Accept(IWriter writer)
        {
            writer.Write(this);
        }
        
        public override string ToString()
        {
            return $"\n{Title}\n" +
                   $"Период: {StartDate:yyyy-MM-dd} - {EndDate:yyyy-MM-dd}\n" +
                   $"Найдено операций: {FilteredOperations.Count}";
        } 
    }// todo хранить счет баланс
}