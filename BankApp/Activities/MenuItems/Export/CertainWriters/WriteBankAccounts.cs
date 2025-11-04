using BankApp.Models;
using BankApp.Services;

namespace BankApp.Activities.MenuItems.Write
{
    public class WriteBankAccounts (IBankAccountService bankAccountService) : WriteObjects
    {
        protected override string ObjectType => "банковские аккаунты";
        protected override List<IIdentifiable> Storage => bankAccountService.GetAll().Cast<IIdentifiable>().ToList();
    }
}