using BankApp.Models;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Export
{
    public abstract class ExportObjects : IMenuItem
    {
        public string Title => $"Экспортировать {ObjectType} ";
        protected abstract string ObjectType { get; }
        protected abstract List<IIdentifiable> Storage { get; }

        public void Execute()
        {
            MenuExecutor.Start([
                new ExportStorageAdapter(new CsvWriter(), Storage),
                new ExportStorageAdapter(new JsonWriter(), Storage),
                new ExportStorageAdapter(new YamlWriter(), Storage),
                new ExportStorageAdapter(new ConsoleWriter(), Storage)
            ], true);
        }
    }
}