using BankApp.Models;
using DomainModel.Models;

namespace DomainModel.Factories
{
    public class BankAccountFactory : Factory
    {
        public override List<string> Fields => ["Id", "Title", "Balance"];

        public override IIdentifiable FactoryMethod(string[] input)
        {
            return new BankAccount(input);
        }

        public override string Name()
        {
            return "BankAccounts";
        }
    }
}