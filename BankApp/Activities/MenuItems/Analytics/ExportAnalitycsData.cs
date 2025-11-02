using Activities;
using BankApp.Activities.MenuItems.Write;
using BankApp.WriteData.CertainTypes;
using DomainModel.WriteData;

namespace BankApp.Activities.MenuItems.Analytics
{
    public abstract class ExportAnalitycsData : IMenuItem {
        public virtual string Title => $"Экспортировать {DataType}";
        protected abstract string DataType { get; }
        protected abstract IWritable  DataObject { get; }// todo мб сузить
    
        public void Execute()
        {
            List<IMenuItem> exportMenuItems =
            [
                new ExportAnalyticsAdapter(new CsvWriter(), DataObject),
                new ExportAnalyticsAdapter(new JsonWriter(), DataObject),
                new ExportAnalyticsAdapter(new YamlWriter(), DataObject),
                new ExportAnalyticsAdapter(new ConsoleWriter(), DataObject),
                new ExitSubMenu()
            ];
            Menu exportMenu = new(exportMenuItems);
            exportMenu.Show();
        }
    }
}