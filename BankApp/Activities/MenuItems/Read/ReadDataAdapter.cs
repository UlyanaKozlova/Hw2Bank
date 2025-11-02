using Activities;
using DataProducers.ReadData;
using DomainModel.Factories;

namespace BankApp.Activities.MenuItems.Read
{
    public class ReadDataAdapter : IMenuItem
    {
        private readonly Factory _factory;
        private readonly IReadData _readData;

        public ReadDataAdapter(Factory factory, IReadData readData)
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