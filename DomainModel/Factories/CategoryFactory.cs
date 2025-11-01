using BankApp.Models;
using DomainModel.Models;

namespace DomainModel.Factories
{
    public class CategoryFactory : Factory
    {
        public override List<string> Fields => ["Id", "Type (Income/Expense)", "Title"];

        public override IIdentifiable FactoryMethod(string[] input)
        {
            return new Category(input);
        }

        public override string Name()
        {
            return "Categories";
        }
    }
}