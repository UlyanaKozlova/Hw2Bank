using BankApp.Activities.MenuItems.Analytics.Adapter;
using BankApp.Activities.MenuItems.Analytics.Counters.CertainCounters;
using BankApp.Services.OperationsService;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Analytics.Counters.Export
{
    public class ExportByCategory(
        IExportAnalyticsAdapterFactory adapterFactory,
        CsvWriter csvWriter,
        JsonWriter jsonWriter,
        YamlWriter yamlWriter,
        ConsoleWriter consoleWriter,
        IOperationService operationService)
        : ExportAnalyticsData(adapterFactory, csvWriter, jsonWriter, yamlWriter, consoleWriter)
    {
        protected override string DataType => "анализ по категориям";
        protected override IExportableAnalytics DataObject => new CountByCategory(operationService.GetAll());
    }
}