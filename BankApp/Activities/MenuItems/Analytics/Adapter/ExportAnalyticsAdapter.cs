using BankApp.Activities.MenuItems.Analytics.Filters;
using BankApp.WriteData;
using BankApp.WriteData.Interfaces;

namespace BankApp.Activities.MenuItems.Analytics.Adapter
{
    /// <summary>
    ///     Адаптер преобразовывают реализации интерфейса IWriter в интерфейс IMenuItem для использования в меню.
    /// </summary>
    public class ExportAnalyticsAdapter(IWriter writer, IWritable obj) : IMenuItem
    {
        public string Title { get; } = writer.Name;

        public void Execute()
        {
            if (obj is IMenuItem menuItem and not Filter)
            {
                menuItem.Execute();
            }

            writer.Execute(obj);

            if (writer is Writer baseWriter)
            {
                baseWriter.Clear();
            }
        }
    }
}