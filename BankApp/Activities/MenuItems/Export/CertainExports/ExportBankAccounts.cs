using BankApp.Models;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.Export.CertainExports
{
    public class ExportBankAccounts(IBankAccountService bankAccountService) : ExportObjects
    {
        protected override string ObjectType => "банковские аккаунты";
        protected override List<IIdentifiable> Storage => bankAccountService.GetAll().Cast<IIdentifiable>().ToList();
    }
}