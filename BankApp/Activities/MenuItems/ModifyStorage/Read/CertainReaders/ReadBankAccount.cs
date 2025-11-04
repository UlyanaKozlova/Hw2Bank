using BankApp.Services;
using DomainModel.Factories;
using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Read
{
    public class ReadBankAccount(IBankAccountFactory bankAccountSFactory) : SubMenuReadData
    {
        protected override string ObjectType => "банковские аккаунты";
        protected override IFactory Factory => bankAccountSFactory;
    }
}