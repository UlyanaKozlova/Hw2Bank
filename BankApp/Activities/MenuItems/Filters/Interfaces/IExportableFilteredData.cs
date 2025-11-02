using DomainModel.Models;
using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Filters.Interfaces
{
    public interface IExportableFilteredData:IWritable
    {
        List<Operation> FilteredOperations { get; }
        DateTime StartDate { get; }
        DateTime EndDate { get; }
    }
}