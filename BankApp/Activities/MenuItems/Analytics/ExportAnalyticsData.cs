using BankApp.Activities.MenuItems.Analytics.Adapter;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Analytics
{
    public abstract class ExportAnalyticsData(
        IExportAnalyticsAdapterFactory adapterFactory,
        CsvWriter csvWriter,
        JsonWriter jsonWriter,
        YamlWriter yamlWriter,
        ConsoleWriter consoleWriter)
        : IMenuItem
    {
        protected abstract string DataType { get; }
        protected abstract IExportableAnalytics DataObject { get; }
        public virtual string Title => $"Аналитика: {DataType}";

        public void Execute()
        {
            MenuExecutor.Start([
                adapterFactory.Create(csvWriter, DataObject),
                adapterFactory.Create(jsonWriter, DataObject),
                adapterFactory.Create(yamlWriter, DataObject),
                adapterFactory.Create(consoleWriter, DataObject)
            ], true);
        }
    }
}