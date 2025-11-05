using BankApp.WriteData.Interfaces;

namespace BankApp.Activities.MenuItems.Analytics.Adapter
{
    public interface IExportAnalyticsAdapterFactory
    {
        ExportAnalyticsAdapter Create(IWriter writer, IWritable obj);
    }
}