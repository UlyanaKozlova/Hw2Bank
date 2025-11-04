using Activities;
using DataProducers.ReadData;
using DomainModel.Factories;

namespace BankApp.Activities.MenuItems.Read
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