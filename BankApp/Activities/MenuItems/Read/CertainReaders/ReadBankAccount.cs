using DomainModel.Factories;

namespace BankApp.Activities.MenuItems.Read
{
    public class ReadBankAccount : SubMenuReadData
    {
        protected override string ObjectType => "Bank Accounts";
        protected override Factory Factory => new BankAccountFactory();
    }
}