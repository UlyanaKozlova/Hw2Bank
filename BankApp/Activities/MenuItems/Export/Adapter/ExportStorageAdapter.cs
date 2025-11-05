using BankApp.Models;
using BankApp.WriteData.Interfaces;

namespace BankApp.Activities.MenuItems.Export.Adapter
{
    /// <summary>
    ///     Адаптер преобразовывают реализации интерфейса IWriter в интерфейс IMenuItem для использования в меню.
    /// </summary>
    public class ExportStorageAdapter(IWriter writer, List<IIdentifiable> storage)
        : IMenuItem
    {
        public string Title { get; } = writer.Name;

        public void Execute()
        {
            writer.Execute(storage);
        }
    }
}