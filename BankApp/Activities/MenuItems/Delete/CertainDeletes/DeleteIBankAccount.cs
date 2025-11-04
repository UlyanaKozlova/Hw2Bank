using BankApp.Storages;
using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Delete.CertainDeletes
{
    public class DeleteIBankAccount: DeleteIdentifiable<BankAccount>
    {

        protected override List<int> AllIds => BankAccountsStorage.Ids.ToList();
        protected override List<BankAccount> Storage => BankAccountsStorage.Storage;
        protected override string ObjectType => "банковский аккаунт";

        protected override void Delete(int usersChoice)
        {
            OperationsStorage.RemoveByBankAccountId(usersChoice);
            BankAccountsStorage.Remove(usersChoice);
        }
    }
}