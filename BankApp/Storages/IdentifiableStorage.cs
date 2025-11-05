using BankApp.Models;

namespace BankApp.Storages
{
    /// <summary>
    ///     Базовая реализация хранилища для идентифицируемых сущностей.
    /// </summary>
    public class IdentifiableStorage<T> : IStorage<T> where T : IIdentifiable
    {
        public List<T> Data { get; } = [];
        public List<int> Ids { get; } = [];
    }
}