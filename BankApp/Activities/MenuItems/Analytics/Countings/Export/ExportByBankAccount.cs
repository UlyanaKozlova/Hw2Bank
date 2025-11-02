using BankApp.Activities.MenuItems.Analytics.Countings.CertainCountings;
using BankApp.Storages;
using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Analytics.Countings.Export
{
    public class ExportByBankAccount:ExportAnalitycsData
    {
        protected override string DataType => "анализ по банковским счетам";
        protected override IWritable DataObject => new CountByBankAccount(OperationsStorage.Storage);
    }
}