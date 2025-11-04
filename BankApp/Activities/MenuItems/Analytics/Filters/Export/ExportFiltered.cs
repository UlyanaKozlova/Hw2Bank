using BankApp.Activities.MenuItems.Analytics;
using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Filters.Export.CertainExports
{
    public class ExportFiltered(Filter filter) : ExportAnalyticsData
    {
        protected override string DataType => "отфильтрованные операции";
        protected override IWritable DataObject => filter;
    }
}