using Activities;
using BankApp.Activities.MenuItems.Filters.Export.CertainExports;
using DomainModel.Models;
using DomainModel.WriteData;
using System.Globalization;

namespace BankApp.Activities.MenuItems.Filters
{
    public class Filter: IMenuItem, IExportableAnalytics
    {
        public string Title => $"Фильтрация - {ObjectType}";
        public string ObjectType => string.Join(" + ", _strategies.Select(s => s.Name));
        public List<Operation> FilteredOperations { get; private set; } = [];
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        
        private readonly List<Operation> _operations;
        private readonly List<IFilter> _strategies = [];
        public Filter(List<Operation> operations, params IFilter[] strategies)
        {
            _operations = operations;
            _strategies.AddRange(strategies);
            if (operations.Any())
            {
                StartDate = operations.Min(op => op.Date);
                EndDate = operations.Max(op => op.Date);
            }
            else
            {
                StartDate = DateTime.MinValue;
                EndDate = DateTime.MaxValue;
            }
        }
        public void Execute()
        {
            Reset();
            foreach (IFilter strategy in _strategies)
            {
                strategy.GetFilterChoice();
            }
            ApplyFilters();
            new ExportFiltered(this).Execute();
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

        private void ApplyFilters()
        {
            FilteredOperations = _operations.ToList();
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
    }
}