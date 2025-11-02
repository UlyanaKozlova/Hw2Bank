using BankApp.Activities.MenuItems.Analytics.CertainAnalytics;
using BankApp.Storages;
using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Analytics.Export.CertainExports
{
    public class ExportProfit : ExportAnalitycsData
    {
        protected override string DataType => "прибыль"; 
        protected override IWritable DataObject => new CountProfit(OperationsStorage.Storage);
    }
    // todo json не записывается
    // todo че с названиями файлов
}