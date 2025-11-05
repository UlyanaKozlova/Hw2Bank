using BankApp.Factories;

namespace BankApp.Read
{
    public interface IReadData
    {
        string Title { get; }
        void Read(IFactory factory);
    }
}