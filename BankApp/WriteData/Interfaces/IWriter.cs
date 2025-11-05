using BankApp.Activities.MenuItems.Analytics.Counters.CertainCounters;
using BankApp.Activities.MenuItems.Analytics.Filters;
using BankApp.Models;

namespace BankApp.WriteData.Interfaces
{
    /// <summary>
    ///     Интерфейс для экспорта данных - паттерн Посетитель.
    ///     Позволяет добавлять новые операции для объектов без изменения их классов
    /// </summary>
    public interface IWriter
    {
        string Name { get; }
        string Type { get; }

        void Execute(List<IIdentifiable> storage);
        void Execute(IWritable obj);
        void Write(Category category);
        void Write(Operation operation);
        void Write(BankAccount bankAccount);

        void Write(CountProfit countProfit);
        void Write(CountByCategory countByCategory);
        void Write(CountByBankAccount countByBankAccount);

        void Write(Filter filter);
    }
}