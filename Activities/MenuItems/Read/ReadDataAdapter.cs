using DataProducers.ReadData;
using DomainModel.Factories;

namespace Activities.MenuItems.Read
{
    public class ReadDataAdapter : ICommand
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