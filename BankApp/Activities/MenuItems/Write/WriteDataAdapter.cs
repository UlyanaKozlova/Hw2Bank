using BankApp.Models;
using DomainModel.WriteData;

namespace Activities.ImportExport.Write
{
    public class WriteDataAdapter(IWriter writer, List<IIdentifiable> storage)
        : ICommand
    {
        public string Title { get; } = writer.Name;

        public void Execute()
        {
            writer.Execute(storage);
        }
    }
}