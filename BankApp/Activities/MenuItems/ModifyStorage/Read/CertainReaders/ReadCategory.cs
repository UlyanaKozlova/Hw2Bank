using DomainModel.Factories;

namespace BankApp.Activities.MenuItems.Read
{
    public class ReadCategory(ICategoryFactory categoryFactory) : SubMenuReadData
    {
        protected override string ObjectType => "категории";
        protected override IFactory Factory => categoryFactory;
    }
}