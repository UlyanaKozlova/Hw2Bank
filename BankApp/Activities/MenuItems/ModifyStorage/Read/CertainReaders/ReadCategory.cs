using BankApp.Activities.MenuItems.ModifyStorage.Read.Adapter;
using BankApp.Factories;
using BankApp.Factories.CategoriesFactory;
using BankApp.Read.CertainTypes;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders
{
    public class ReadCategory(
        IReadDataAdapterFactory adapterFactory,
        ReadFromCsv readFromCsv,
        ReadFromJson readFromJson,
        ReadFromYaml readFromYaml,
        ReadFromConsole readFromConsole,
        ICategoryFactory categoryFactory)
        : SubMenuReadData(adapterFactory, readFromCsv, readFromJson, readFromYaml, readFromConsole)
    {
        protected override string ObjectType => "категории";
        protected override IFactory Factory => categoryFactory;
    }
}