using BankApp.Models;
using BankApp.WriteData.Interfaces;

namespace BankApp.Activities.MenuItems.Export.Adapter
{
    /// <summary>
    ///     Фабрика для создания адаптеров для экспорта хранилищ.
    /// </summary>
    public class ExportStorageAdapterFactory : IExportStorageAdapterFactory
    {
        public ExportStorageAdapter Create(IWriter writer, List<IIdentifiable> storage)
        {
            return new ExportStorageAdapter(writer, storage);
        }
    }
}