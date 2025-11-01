using Activities.MenuItems.Write.CertainTypes;
using BankApp.Models;
using BankApp.Storages;

namespace Activities.ImportExport.Write.CertainTypes
{
    public class WriteBankAccounts : WriteObjects
    {
        protected override string ObjectType => "Bank Accounts";
        protected override List<IIdentifiable> Storage => BankAccountsStorage.Storage.Cast<IIdentifiable>().ToList();
    }
}