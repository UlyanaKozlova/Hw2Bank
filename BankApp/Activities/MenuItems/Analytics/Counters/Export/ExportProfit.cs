using BankApp.Activities.MenuItems.Analytics.CertainAnalytics;
using BankApp.Services;
using BankApp.Storages;
using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Analytics.Export.CertainExports
{
    public class ExportProfit (IOperationService operationService): ExportAnalyticsData
    {
        protected override string DataType => "прибыль"; 
        protected override IWritable DataObject => new CountProfit(operationService.GetAll());
    }
}