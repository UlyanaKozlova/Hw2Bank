namespace BankApp.Activities.MenuItems.Analytics.Filters.Export
{
    public class ExportFiltered(Filter filter) : ExportAnalyticsData
    {
        protected override string DataType => "отфильтрованные операции";
        protected override IExportableAnalytics DataObject => filter;
    }
}