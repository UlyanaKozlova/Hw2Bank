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
        protected abstract Factory Factory { get; }
        public void Execute()
        {
            List<IMenuItem> mainMenuItems =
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