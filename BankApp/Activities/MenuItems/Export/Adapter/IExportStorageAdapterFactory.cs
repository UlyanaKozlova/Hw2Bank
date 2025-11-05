using BankApp.Models;
using BankApp.WriteData.Interfaces;

namespace BankApp.Activities.MenuItems.Export.Adapter
{
    public interface IExportStorageAdapterFactory
    {
        ExportStorageAdapter Create(IWriter writer, List<IIdentifiable> storage);
    }
}