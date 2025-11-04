using BankApp.Models;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects.CertainDeletes
{
    public class DeleteBankAccount(IBankAccountService bankAccountService, IOperationService operationService)
        : DeleteIdentifiable<BankAccount>
    {
        protected override List<int> AllIds => bankAccountService.GerIds();
        protected override List<BankAccount> Storage => bankAccountService.GetAll();
        protected override string ObjectType => "банковский аккаунт";

        protected override void Delete(int usersChoice)
        {
            operationService.RemoveByBankAccountId(usersChoice);
            bankAccountService.Remove(usersChoice);
        }
    }
}