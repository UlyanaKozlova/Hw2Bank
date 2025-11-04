using BankApp.Storages;
using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Edit.CertainEdits
{
    public class EditBankAccount:EditIdentifiable<BankAccount>
    {
        protected override string ObjectType => "название банковского аккаунта";
        protected override List<int> AllIds => BankAccountsStorage.Ids.ToList();
        protected override List<BankAccount> Storage => BankAccountsStorage.Storage.ToList();
        protected override void Edit(int usersChoice)
        {
            Storage[AllIds.IndexOf(usersChoice)].Name = GetNewFieldChoice(); // todo менять сторедж операций
        }
    }
}