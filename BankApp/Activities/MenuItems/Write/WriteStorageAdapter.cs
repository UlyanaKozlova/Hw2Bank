using Activities;
using BankApp.Models;
using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Write
{
    public class WriteStorageAdapter(IWriter writer, List<IIdentifiable> storage)
        : IMenuItem
    {
        public string Title { get; } = writer.Name;

        public void Execute()
        {
            writer.Execute(storage);
        }
    }
}