using BankApp.Models;

namespace BankApp.Storages.BankAccountsStorage
{
    public class BankAccountStorage : IdentifiableStorage<BankAccount>, IBankAccountStorage;
}