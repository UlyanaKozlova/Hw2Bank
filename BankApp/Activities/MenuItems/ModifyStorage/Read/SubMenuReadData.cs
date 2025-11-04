using Activities;
using BankApp.ReadData;
using DomainModel.Factories;
using DomainModel.Read.CertainTypes;

namespace BankApp.Activities.MenuItems.Read
{
    public abstract class SubMenuReadData : IMenuItem
    {
        public string Title => $"Импортировать {ObjectType}";
        protected abstract string ObjectType { get; }
        protected abstract IFactory Factory { get; }

        public void Execute()
        {
            MenuExecutor.Start([
                new ReadDataAdapter(Factory, new ReadFromCsv()),
                new ReadDataAdapter(Factory, new ReadFromJson()),
                new ReadDataAdapter(Factory, new ReadFromYaml()),
                new ReadDataAdapter(Factory, new ReadFromConsole())
            ], true);
        }
    }
}