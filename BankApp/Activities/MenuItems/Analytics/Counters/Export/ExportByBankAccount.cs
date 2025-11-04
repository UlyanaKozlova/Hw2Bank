using BankApp.Activities.MenuItems.Analytics.Counters.CertainCounters;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.Analytics.Counters.Export
{
    public class ExportByBankAccount(IOperationService operationService) : ExportAnalyticsData
    {
        protected override string DataType => "анализ по банковским счетам";
        protected override IExportableAnalytics DataObject => new CountByBankAccount(operationService.GetAll());
    }
}