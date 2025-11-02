using BankApp.Activities.MenuItems.Filters.Interfaces;

namespace BankApp.Activities.MenuItems.Filters.Export.CertainExports
{
    public class ExportFilteredOperations(FilterOperations filterOperations) : ExportFilteredData
    {
        protected override IExportableFilteredData FilteredDataObject => filterOperations;
        protected override string FilteredDataType => "отфильтрованные операции";
    }
}