using BankApp.Factories.Interfaces;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders
{
    public class ReadOperation(IOperationFactory operationFactory) : SubMenuReadData
    {
        protected override string ObjectType => "операции";

        protected override IFactory Factory => operationFactory;
    }
}