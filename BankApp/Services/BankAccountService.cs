using BankApp.Storages;
using DomainModel.Models;

namespace BankApp.Services
{
    public class BankAccountService(IdentifiableStorage<BankAccount> storage)
        : IdentifiableService<BankAccount>(storage), IBankAccountService;
}