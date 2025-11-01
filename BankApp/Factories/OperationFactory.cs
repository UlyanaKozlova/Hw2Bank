using BankApp.Models;
using DomainModel.Models;

namespace DomainModel.Factories
{
    public class OperationFactory : Factory
    {
        public override List<string> Fields =>
        [
            "Id", "Type (Income/Expense)", "BankAccountId", "Amount", "Date (YYYY-MM-DD)", "Description (can be empty)",
            "CategoryId"
        ];

        public override IIdentifiable FactoryMethod(string[] input)
        {
            return new Operation(input);
        }

        public override string Name()
        {
            return "Operations";
        }
    }
}