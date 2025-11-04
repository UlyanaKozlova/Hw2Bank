using BankApp.Activities.MenuItems.Analytics.Countings.CertainCountings;
using BankApp.Services;
using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Analytics.Countings.Export
{
    public class ExportByBankAccount(IOperationService operationService):ExportAnalyticsData
    {
        protected override string DataType => "анализ по банковским счетам";
        protected override IWritable DataObject => new CountByBankAccount(operationService.GetAll());
    }
}