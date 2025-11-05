using BankApp.Activities.MenuItems.Export.Adapter;
using BankApp.Models;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Export
{
    public abstract class ExportObjects(
        IExportStorageAdapterFactory adapterFactory,
        CsvWriter csvWriter,
        JsonWriter jsonWriter,
        YamlWriter yamlWriter,
        ConsoleWriter consoleWriter)
        : IMenuItem
    {
        protected abstract string ObjectType { get; }
        protected abstract List<IIdentifiable> Storage { get; }
        public string Title => $"Экспортировать {ObjectType} ";

        public void Execute()
        {
            MenuExecutor.Start([
                adapterFactory.Create(csvWriter, Storage),
                adapterFactory.Create(jsonWriter, Storage),
                adapterFactory.Create(yamlWriter, Storage),
                adapterFactory.Create(consoleWriter, Storage)
            ], true);
        }
    }
}