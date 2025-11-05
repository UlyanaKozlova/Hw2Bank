using BankApp.Models;
using BankApp.Storages.BankAccountsStorage;

namespace BankApp.Services.BankAccountsService
{
    public class BankAccountService(IBankAccountStorage storage)
        : IdentifiableService<BankAccount>(storage), IBankAccountService;
}