using BankApp.Factories;
using BankApp.Read;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read.Adapter
{
    /// <summary>
    ///     Адаптер преобразовывают реализации интерфейса IReadData в интерфейс IMenuItem для использования в меню.
    /// </summary>
    public class ReadDataAdapter : IMenuItem
    {
        private readonly IFactory _factory;
        private readonly IReadData _readData;

        public ReadDataAdapter(IFactory factory, IReadData readData)
        {
            _factory = factory;
            _readData = readData;
            Title = _readData.Title;
        }

        public string Title { get; }

        public void Execute()
        {
            _readData.Read(_factory);
        }
    }
}