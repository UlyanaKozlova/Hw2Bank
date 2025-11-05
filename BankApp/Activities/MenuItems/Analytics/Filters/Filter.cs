using BankApp.Activities.MenuItems.Analytics.Adapter;
using BankApp.Activities.MenuItems.Analytics.Filters.Export;
using BankApp.Models;
using BankApp.WriteData.CertainTypes;
using BankApp.WriteData.Interfaces;

namespace BankApp.Activities.MenuItems.Analytics.Filters
{
    public class Filter : IMenuItem, IExportableAnalytics
    {
        private readonly IExportAnalyticsAdapterFactory _adapterFactory;
        private readonly ConsoleWriter _consoleWriter;
        private readonly CsvWriter _csvWriter;
        private readonly JsonWriter _jsonWriter;
        private readonly List<Operation> _operations;
        private readonly List<IFilter> _strategies = [];
        private readonly YamlWriter _yamlWriter;

        public Filter(
            List<Operation> operations,
            IExportAnalyticsAdapterFactory adapterFactory,
            CsvWriter csvWriter,
            JsonWriter jsonWriter,
            YamlWriter yamlWriter,
            ConsoleWriter consoleWriter,
            params IFilter[] strategies)
        {
            _operations = operations;
            _adapterFactory = adapterFactory;
            _csvWriter = csvWriter;
            _jsonWriter = jsonWriter;
            _yamlWriter = yamlWriter;
            _consoleWriter = consoleWriter;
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

        public List<Operation> FilteredOperations { get; private set; } = [];
        public string ObjectType => string.Join(" + ", _strategies.Select(s => s.Name));
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }

        public void Accept(IWriter writer)
        {
            writer.Write(this);
        }

        public string Title => $"Фильтрация - {ObjectType}";

        public void Execute()
        {
            Reset();
            foreach (IFilter strategy in _strategies)
            {
                strategy.GetFilterChoice();
            }

            ApplyFilters();
            ExportFiltered exportFiltered = new(
                _adapterFactory,
                _csvWriter,
                _jsonWriter,
                _yamlWriter,
                _consoleWriter,
                this);
            exportFiltered.Execute();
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

        public override string ToString()
        {
            return $"\n{Title}\n" +
                   $"Период: {StartDate:yyyy-MM-dd} - {EndDate:yyyy-MM-dd}\n" +
                   $"Подходящих операций: {FilteredOperations.Count}";
        }
    }
}