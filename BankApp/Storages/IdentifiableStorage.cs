using BankApp.Models;

namespace BankApp.Storages
{
    public class IdentifiableStorage<T> : IStorage where T : IIdentifiable
    {
        public static List<T> Storage { get; } = [];
        public  static List<int> Ids { get; } = [];


        public static void UpdateStorage(List<T> data)
        {
            foreach (T t in data)
            {
                UpdateStorage(t);
            }
        }

        private static void UpdateStorage(T item)
        {
            Storage.Add(item);
        }

        public static int  LastId()
        {
            return Ids.Count>0? Ids[^1]+1:1;
        }

        public static void Remove(int id)
        {
            Storage.RemoveAt(Ids.IndexOf(id));
            Ids.Remove(id);
        }

        public static bool IdExists(int id)
        {
            return Ids.Contains(id);
        }

        public static T Get(int id)
        {
            foreach (T item in Storage.Where(item => item.Id == id))
            {
                return item;
            }
            return default!;
        }

        public static int Count()
        {
            return Storage.Count;
        }
    }
}