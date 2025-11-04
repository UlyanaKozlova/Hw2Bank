using BankApp.Activities.MenuItems.Analytics.Counters.CertainCounters;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.Analytics.Counters.Export
{
    public class ExportProfit(IOperationService operationService) : ExportAnalyticsData
    {
        protected override string DataType => "прибыль";
        protected override IExportableAnalytics DataObject => new CountProfit(operationService.GetAll());
    }
}