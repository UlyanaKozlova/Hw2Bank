using DomainModel.Factories;

namespace DataProducers.ReadData
{
    public interface IReadData
    {
        string Title { get; }
        void Read(IFactory factory);
    }
}