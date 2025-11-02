using Activities;
using BankApp.Activities.MenuItems.Write;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Analytics
{
    public abstract class ExportAnalytics:IMenuItem
    {
        public virtual string Title => $"Экспортировать {AnalyticsType} аналитику.";
        protected abstract string AnalyticsType { get; }
        protected abstract IExportableAnalytics Analytics { get; }
        public void Execute()
        {
            List<IMenuItem> mainMenuItems =
            [
                new WriteObjAdapter(new CsvWriter(), Analytics),
                new WriteObjAdapter(new JsonWriter(), Analytics),
                new WriteObjAdapter(new YamlWriter(), Analytics),
                new WriteObjAdapter(new ConsoleWriter(), Analytics),
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}