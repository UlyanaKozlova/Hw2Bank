using BankApp.Models;

namespace BankApp.Storages
{
    /// <summary>
    ///     Интерфейс хранилища для идентифицируемых сущностей.
    /// </summary>
    public interface IStorage<T> where T : IIdentifiable
    {
        List<T> Data { get; }
        List<int> Ids { get; }
    }
}