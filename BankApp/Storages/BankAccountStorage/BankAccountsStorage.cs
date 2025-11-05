using BankApp.Models;

namespace BankApp.Storages
{
    public class BankAccountsStorage : IdentifiableStorage<BankAccount>, IBankAccountStorage;
}