using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems
{
    public interface IExportableAnalytics : IWritable
    {
        string ObjectType { get; }
        DateTime StartDate { get; }
        DateTime EndDate { get; }
    }
}