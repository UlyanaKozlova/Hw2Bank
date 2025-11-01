using Activities.ImportExport.Write;
using BankApp.Models;
using DomainModel.WriteData;

namespace Activities.MenuItems.Write.CertainTypes
{
    public abstract class WriteObjects : ICommand
    {
        protected abstract string ObjectType { get; }
        protected abstract List<IIdentifiable> Storage { get; }
        public string Title => $"Экспортировать {ObjectType}.";

        public void Execute()
        {
            List<ICommand> mainMenuItems =
            [
                new WriteDataAdapter(new CsvWriter(), Storage),
                new WriteDataAdapter(new JsonWriter(), Storage),
                new WriteDataAdapter(new YamlWriter(), Storage),
                new WriteDataAdapter(new ConsoleWriter(), Storage),
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}