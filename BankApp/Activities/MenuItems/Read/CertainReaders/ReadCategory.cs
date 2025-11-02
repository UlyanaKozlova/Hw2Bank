using DomainModel.Factories;

namespace BankApp.Activities.MenuItems.Read
{
    public class ReadCategory : SubMenuReadData
    {
        protected override string ObjectType => "Categories";
        protected override Factory Factory => new CategoryFactory();
    }
}