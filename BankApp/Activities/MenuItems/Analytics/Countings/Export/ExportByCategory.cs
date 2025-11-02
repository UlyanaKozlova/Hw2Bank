using BankApp.Activities.MenuItems.Analytics.Countings.CertainCountings;
using BankApp.Storages;
using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Analytics.Countings.Export
{
    public class ExportByCategory: ExportAnalitycsData
    {
        protected override string DataType => "анализ по категориям";
        protected override IWritable DataObject => new CountByCategory(OperationsStorage.Storage);
    }
}