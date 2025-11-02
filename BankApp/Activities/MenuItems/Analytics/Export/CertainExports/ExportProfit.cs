using BankApp.Activities.MenuItems.Analytics.CertainAnalytics;
using BankApp.Storages;

namespace BankApp.Activities.MenuItems.Analytics.Export.CertainExports
{
    public class ExportProfit : ExportAnalytics
    {
        protected override string AnalyticsType => "прибыль"; 
        protected override IExportableAnalytics Analytics => new CountProfit(OperationsStorage.Storage);
    }
    // todo json не записывается
    // todo че с названиями файлов
}