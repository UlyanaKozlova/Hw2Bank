using BankApp.Activities.MenuItems.Analytics.Adapter;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Analytics.Filters.Export
{
    public class ExportFiltered(
        IExportAnalyticsAdapterFactory adapterFactory,
        CsvWriter csvWriter,
        JsonWriter jsonWriter,
        YamlWriter yamlWriter,
        ConsoleWriter consoleWriter,
        Filter filter)
        : ExportAnalyticsData(adapterFactory, csvWriter, jsonWriter, yamlWriter, consoleWriter)
    {
        protected override string DataType => "отфильтрованные операции";
        protected override IExportableAnalytics DataObject => filter;
    }
}