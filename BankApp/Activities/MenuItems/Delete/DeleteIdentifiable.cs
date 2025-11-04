using Activities;
using BankApp.Models;
using BankApp.Storages;

namespace BankApp.Activities.MenuItems.Delete
{
    public abstract class DeleteIdentifiable<T>:IMenuItem where T:IIdentifiable
    {
        protected abstract List<int> AllIds { get; }
        protected abstract List<T> Storage { get; }
        protected abstract string ObjectType { get; }

        public string Title => $"Удалить {ObjectType}.";

        public void Execute()
        {
            if (GetUsersChoice(out int usersChoice))
            {
                Delete(usersChoice);
            } 
        }

        protected abstract void Delete(int usersChoice);

        private bool GetUsersChoice(out int usersChoiceId)
        {
            Console.WriteLine("Доступные для удаления объекты:");
            for (int i = 0; i < IdentifiableStorage<T>.Count(); i++)
            {
                Console.WriteLine(Storage[i]);
            }

            Console.Write("Введите  id (число): ");
            string usersChoice = Console.ReadLine() ?? "";
            if (int.TryParse(usersChoice, out usersChoiceId) && AllIds.Contains(usersChoiceId))
            {
                Console.WriteLine($"Выбранный id для удаления: {usersChoiceId}.");
                return true;
            }
            Console.WriteLine($"Выбранный id {usersChoice} некорректен.");
            usersChoiceId = -1;
            return false;
        }
    }
}