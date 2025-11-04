using DomainModel.Factories;

namespace BankApp.Activities.MenuItems.Read
{
    public class ReadOperation : SubMenuReadData
    {
        protected override string ObjectType => "Operations";
        protected override Factory Factory => new OperationFactory();
    }
}