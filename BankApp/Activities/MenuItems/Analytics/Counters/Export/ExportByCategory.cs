using BankApp.Activities.MenuItems.Analytics.Counters.CertainCounters;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.Analytics.Counters.Export
{
    public class ExportByCategory(IOperationService operationService) : ExportAnalyticsData
    {
        protected override string DataType => "анализ по категориям";
        protected override IExportableAnalytics DataObject => new CountByCategory(operationService.GetAll());
    }
}