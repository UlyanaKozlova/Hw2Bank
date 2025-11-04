using BankApp.Models;
using BankApp.Storages;

namespace BankApp.Activities.MenuItems.ModifyStorage
{
    public abstract class Modifier<T> where T: IIdentifiable
    {
        protected abstract string ObjectType { get; }
        protected abstract List<int> AllIds { get; }
        protected abstract List<T> Storage { get; }
        protected bool TryGetUsersChoice(out int usersChoiceId)
        {
            Console.WriteLine("Доступные объекты:");
            for (int i = 0; i < IdentifiableStorage<T>.Count(); i++)
            {
                Console.WriteLine(Storage[i]);
            }

            Console.Write("Введите  id (число): ");
            string usersChoice = Console.ReadLine() ?? "";
            if (int.TryParse(usersChoice, out usersChoiceId) && AllIds.Contains(usersChoiceId))
            {
                Console.WriteLine($"Выбранный id: {usersChoiceId}.");
                return true;
            }
            Console.WriteLine($"Выбранный id {usersChoice} некорректен.");
            usersChoiceId = -1;
            return false;
        }
    }
}