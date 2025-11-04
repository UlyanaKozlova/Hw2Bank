using BankApp.Factories.Interfaces;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders
{
    public class ReadBankAccount(IBankAccountFactory bankAccountSFactory) : SubMenuReadData
    {
        protected override string ObjectType => "банковские аккаунты";
        protected override IFactory Factory => bankAccountSFactory;
    }
}