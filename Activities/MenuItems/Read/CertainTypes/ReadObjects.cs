using Activities.MenuItems.Read;
using BankApp.ReadData;
using DomainModel.Factories;
using DomainModel.Read.CertainTypes;

namespace Activities.ImportExport.Read
{
    public abstract class ReadObjects : ICommand
    {
        protected abstract string ObjectType { get; }
        protected abstract Factory Factory { get; }
        public string Title => $"Импортировать {ObjectType}";

        public void Execute()
        {
            List<ICommand> mainMenuItems =
            [
                new ReadDataAdapter(Factory, new ReadFromCsv()),
                new ReadDataAdapter(Factory, new ReadFromJson()),
                new ReadDataAdapter(Factory, new ReadFromYaml()),
                new ReadDataAdapter(Factory, new ReadFromConsole()),
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}