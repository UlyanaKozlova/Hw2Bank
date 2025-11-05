using BankApp.Activities.MenuItems.ModifyStorage.Read.Adapter;
using BankApp.Factories;
using BankApp.Factories.OperationsFactory;
using BankApp.Read.CertainTypes;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders
{
    public class ReadOperation(
        IReadDataAdapterFactory adapterFactory,
        ReadFromCsv readFromCsv,
        ReadFromJson readFromJson,
        ReadFromYaml readFromYaml,
        ReadFromConsole readFromConsole,
        IOperationFactory operationFactory)
        : SubMenuReadData(adapterFactory, readFromCsv, readFromJson, readFromYaml, readFromConsole)
    {
        protected override string ObjectType => "операции";
        protected override IFactory Factory => operationFactory;
    }
}