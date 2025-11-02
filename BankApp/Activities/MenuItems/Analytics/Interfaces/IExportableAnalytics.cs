using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Analytics
{
    public interface IExportableAnalytics:IWritable
    {
        string AnalyticsType { get; }
        DateTime StartDate { get; }
        DateTime EndDate { get; }
    }
}