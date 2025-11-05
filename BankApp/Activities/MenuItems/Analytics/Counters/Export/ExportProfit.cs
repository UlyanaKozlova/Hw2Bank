using BankApp.Activities.MenuItems.Analytics.Adapter;
using BankApp.Activities.MenuItems.Analytics.Counters.CertainCounters;
using BankApp.Services.OperationsService;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Analytics.Counters.Export
{
    public class ExportProfit(
        IExportAnalyticsAdapterFactory adapterFactory,
        CsvWriter csvWriter,
        JsonWriter jsonWriter,
        YamlWriter yamlWriter,
        ConsoleWriter consoleWriter,
        IOperationService operationService)
        : ExportAnalyticsData(adapterFactory, csvWriter, jsonWriter, yamlWriter, consoleWriter)
    {
        protected override string DataType => "прибыль";
        protected override IExportableAnalytics DataObject => new CountProfit(operationService.GetAll());
    }
}