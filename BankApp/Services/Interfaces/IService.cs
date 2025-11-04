using BankApp.Models;

namespace BankApp.Services.Interfaces
{
    public interface IService<T> where T : IIdentifiable
    {
        public void UpdateStorage(T identifiable);
        public void UpdateStorage(List<T> data);
        public T Get(int id);
        public bool Exists(int id);
        public int LastId();
        public void Remove(int id);
        List<T> GetAll();
        List<int> GerIds();
        public bool IsNotEmpty();
    }
}