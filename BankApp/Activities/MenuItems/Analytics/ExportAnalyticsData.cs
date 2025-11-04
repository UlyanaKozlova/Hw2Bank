using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Analytics
{
    public abstract class ExportAnalyticsData : IMenuItem
    {
        public virtual string Title => $"Аналитика: {DataType}";
        protected abstract string DataType { get; }
        protected abstract IExportableAnalytics DataObject { get; } 

        public void Execute()
        {
            MenuExecutor.Start([
                new ExportAnalyticsAdapter(new CsvWriter(), DataObject),
                new ExportAnalyticsAdapter(new JsonWriter(), DataObject),
                new ExportAnalyticsAdapter(new YamlWriter(), DataObject),
                new ExportAnalyticsAdapter(new ConsoleWriter(), DataObject)
            ], true);
        }
    }
}