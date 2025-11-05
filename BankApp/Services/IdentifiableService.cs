using BankApp.Models;
using BankApp.Storages;

namespace BankApp.Services
{
    /// <summary>
    ///     Базовая реализация сервиса для идентифицируемых сущностей.
    /// </summary>
    public class IdentifiableService<T>(IStorage<T> storage) : IService<T>
        where T : IIdentifiable
    {
        protected IStorage<T> Storage { get; } = storage;

        public virtual void UpdateStorage(T identifiable)
        {
            Storage.Data.Add(identifiable);
            Storage.Ids.Add(identifiable.Id);
        }

        public virtual void UpdateStorage(List<T> data)
        {
            foreach (T t in data)
            {
                UpdateStorage(t);
            }
        }

        public T Get(int id)
        {
            foreach (T item in Storage.Data.Where(item => item.Id == id))
            {
                return item;
            }

            return default!;
        }

        public bool Exists(int id)
        {
            return Storage.Ids.Contains(id);
        }

        public int LastId()
        {
            return Storage.Ids.Count > 0 ? Storage.Ids[^1] + 1 : 1;
        }

        public void Remove(int id)
        {
            Storage.Data.RemoveAt(Storage.Ids.IndexOf(id));
            Storage.Ids.Remove(id);
        }

        public List<T> GetAll()
        {
            return [..Storage.Data];
        }

        public List<int> GerIds()
        {
            return Storage.Ids;
        }

        public bool IsNotEmpty()
        {
            return Storage.Data.Any();
        }
    }
}