using BankApp.Models;
using BankApp.Services.Interfaces;
using BankApp.Storages;

namespace BankApp.Services
{
    public class BankAccountService(IBankAccountStorage storage)
        : IdentifiableService<BankAccount>(storage), IBankAccountService;
}