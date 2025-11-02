using BankApp.Models;
using BankApp.Storages;

namespace BankApp.Activities.MenuItems.Write
{
    public class WriteBankAccounts : WriteObjects
    {
        protected override string ObjectType => "Bank Accounts";
        protected override List<IIdentifiable> Storage => BankAccountsStorage.Storage.Cast<IIdentifiable>().ToList();
    }
}