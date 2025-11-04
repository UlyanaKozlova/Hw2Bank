using Activities;
using BankApp.Models;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Write
{
    public abstract class WriteObjects : IMenuItem
    {
        public string Title => $"Экспортировать {ObjectType}.";
        protected abstract string ObjectType { get; }
        protected abstract List<IIdentifiable> Storage { get; }

        public void Execute()
        {
            MenuExecutor.Start([
                new WriteStorageAdapter(new CsvWriter(), Storage),
                new WriteStorageAdapter(new JsonWriter(), Storage),
                new WriteStorageAdapter(new YamlWriter(), Storage),
                new WriteStorageAdapter(new ConsoleWriter(), Storage)
            ], true);
        }
    }
}