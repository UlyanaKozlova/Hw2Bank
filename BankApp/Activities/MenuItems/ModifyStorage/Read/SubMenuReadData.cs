using BankApp.Activities.MenuItems.ModifyStorage.Read.Adapter;
using BankApp.Factories;
using BankApp.Read.CertainTypes;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read
{
    /// <summary>
    ///     Подпункт меню для выбора формата экспортируемых данных.
    /// </summary>
    public abstract class SubMenuReadData(
        IReadDataAdapterFactory adapterFactory,
        ReadFromCsv readFromCsv,
        ReadFromJson readFromJson,
        ReadFromYaml readFromYaml,
        ReadFromConsole readFromConsole)
        : IMenuItem
    {
        protected abstract string ObjectType { get; }
        protected abstract IFactory Factory { get; }
        public string Title => $"Импортировать {ObjectType}";

        public void Execute()
        {
            MenuExecutor.Start([
                adapterFactory.Create(Factory, readFromCsv),
                adapterFactory.Create(Factory, readFromJson),
                adapterFactory.Create(Factory, readFromYaml),
                adapterFactory.Create(Factory, readFromConsole)
            ], true);
        }
    }
}