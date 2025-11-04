using BankApp.Factories.Interfaces;
using BankApp.Read;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read
{
    public class ReadDataAdapter : IMenuItem
    {
        public string Title { get; }
        private readonly IFactory _factory;
        private readonly IReadData _readData;

        public ReadDataAdapter(IFactory factory, IReadData readData)
        {
            _factory = factory;
            _readData = readData;
            Title = _readData.Title;
        }

        public void Execute()
        {
            _readData.Read(_factory);
        }
    }
}