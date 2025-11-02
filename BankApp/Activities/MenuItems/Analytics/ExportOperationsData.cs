using Activities;
using BankApp.Activities.MenuItems.Write;
using BankApp.WriteData.CertainTypes;
using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Analytics
{
    public abstract class ExportOperationsData : IMenuItem {
        public virtual string Title => $"Экспортировать {DataType}";
        protected abstract string DataType { get; }
        protected abstract IWritable  DataObject { get; }
    
        public void Execute()
        {
            List<IMenuItem> exportMenuItems =
            [
                new WriteObjAdapter(new CsvWriter(), DataObject),
                new WriteObjAdapter(new JsonWriter(), DataObject),
                new WriteObjAdapter(new YamlWriter(), DataObject),
                new WriteObjAdapter(new ConsoleWriter(), DataObject),
                new ExitSubMenu()
            ];
            Menu exportMenu = new(exportMenuItems);
            exportMenu.Show();
        }
    }
}