using BankApp.Activities.MenuItems.ModifyStorage.Read.Adapter;
using BankApp.Factories;
using BankApp.Factories.BankAccountsFactory;
using BankApp.Read.CertainTypes;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders
{
    public class ReadBankAccount(
        IReadDataAdapterFactory adapterFactory,
        ReadFromCsv readFromCsv,
        ReadFromJson readFromJson,
        ReadFromYaml readFromYaml,
        ReadFromConsole readFromConsole,
        IBankAccountFactory bankAccountFactory)
        : SubMenuReadData(adapterFactory, readFromCsv, readFromJson, readFromYaml, readFromConsole)
    {
        protected override string ObjectType => "банковские аккаунты";
        protected override IFactory Factory => bankAccountFactory;
    }
}