using BankApp.Models;

namespace BankApp.Storages
{
    public class IdentifiableStorage<T> : IStorage where T : IIdentifiable
    {
        public static List<T> Storage { get; } = [];
        private static List<int> Ids { get; } = [];

        public static void UpdateStorage(List<T> data)
        {
            foreach (T t in data)
            {
                UpdateStorage(t);
            }
        }

        private static void UpdateStorage(T item)
        {
            if (Ids.Contains(item.Id))
            {
                Console.WriteLine(item + "Id already exists!");
                return;
            }

            Ids.Add(item.Id);
            Storage.Add(item);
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
    }
}