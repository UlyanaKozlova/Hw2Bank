using BankApp.Models;
using BankApp.Services.BankAccountsService;

namespace BankApp.Activities.MenuItems.ModifyStorage.EditObjects.CertainEdits
{
    /// <summary>
    ///     Подпункт меню для редактирования названия банковского аккаунта.
    /// </summary>
    public class EditBankAccount(IBankAccountService bankAccountService) : EditIdentifiable<BankAccount>
    {
        protected override string ObjectType => "название банковского аккаунта";
        protected override List<int> AllIds => bankAccountService.GerIds();
        protected override List<BankAccount> Storage => bankAccountService.GetAll();

        protected override void Edit(int usersChoice)
        {
            Storage[AllIds.IndexOf(usersChoice)].Name = GetNewFieldChoice();
        }
    }
}