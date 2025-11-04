using BankApp.Models;
using BankApp.WriteData.Interfaces;

namespace BankApp.Activities.MenuItems.Export
{
    public class ExportStorageAdapter(IWriter writer, List<IIdentifiable> storage)
        : IMenuItem
    {
        public string Title { get; } = writer.Name;

        public void Execute()
        {
            writer.Execute(storage);
        }
    }
}