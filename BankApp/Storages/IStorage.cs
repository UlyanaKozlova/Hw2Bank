using BankApp.Models;

namespace BankApp.Storages
{
    public interface IStorage<T> where T : IIdentifiable
    {
        List<T> Data { get; }
        List<int> Ids { get; }
        
    }
}