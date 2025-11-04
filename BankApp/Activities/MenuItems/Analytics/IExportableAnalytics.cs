using BankApp.WriteData.Interfaces;

namespace BankApp.Activities.MenuItems.Analytics
{
    public interface IExportableAnalytics : IWritable
    {
        string ObjectType { get; }
        DateTime StartDate { get; }
        DateTime EndDate { get; }
    }
}