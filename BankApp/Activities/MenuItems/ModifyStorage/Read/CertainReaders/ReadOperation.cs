using BankApp.Services;
using DomainModel.Factories;

namespace BankApp.Activities.MenuItems.Read
{
    public class ReadOperation(IOperationFactory operationFactory) : SubMenuReadData
    {
        protected override string ObjectType => "операции";

        protected override IFactory Factory => operationFactory;
    }
}