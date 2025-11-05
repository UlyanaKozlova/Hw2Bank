using BankApp.WriteData.Interfaces;

namespace BankApp.Activities.MenuItems.Analytics.Adapter
{
    /// <summary>
    ///     Фабрика для создания адаптеров для экспорта аналитики.
    /// </summary>
    public class ExportAnalyticsAdapterFactory : IExportAnalyticsAdapterFactory
    {
        public ExportAnalyticsAdapter Create(IWriter writer, IWritable obj)
        {
            return new ExportAnalyticsAdapter(writer, obj);
        }
    }
}