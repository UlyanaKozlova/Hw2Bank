using Activities;
using BankApp.Activities.MenuItems.Filters.Interfaces;
using BankApp.Activities.MenuItems.Write;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Filters
{
    public abstract class ExportFilteredData:IMenuItem
    {
        public virtual string Title => $"Экспортировать {FilteredDataType}";
        protected abstract string FilteredDataType { get; }
        protected abstract IExportableFilteredData FilteredDataObject { get; }
        
        public void Execute()
        {
            List<IMenuItem> exportMenuItems =
            [
                new WriteObjAdapter(new CsvWriter(), FilteredDataObject),
                new WriteObjAdapter(new JsonWriter(), FilteredDataObject),
                new WriteObjAdapter(new YamlWriter(), FilteredDataObject),
                new WriteObjAdapter(new ConsoleWriter(), FilteredDataObject),
                new ExitSubMenu()
            ];
            Menu exportMenu = new(exportMenuItems);
            exportMenu.Show();
        }
    }
}