using BankApp.Factories.Interfaces;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders
{
    public class ReadCategory(ICategoryFactory categoryFactory) : SubMenuReadData
    {
        protected override string ObjectType => "категории";
        protected override IFactory Factory => categoryFactory;
    }
}