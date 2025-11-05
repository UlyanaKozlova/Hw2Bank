using BankApp.Models;

namespace BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects
{
    public abstract class DeleteIdentifiable<T> : Modifier<T>, IMenuItem where T : IIdentifiable
    {
        public string Title => $"Удалить {ObjectType}";

        public void Execute()
        {
            if (TryGetUsersChoice(out int usersChoice))
            {
                Delete(usersChoice);
                Console.WriteLine("Объект успешно удален!");
            }
        }

        protected abstract void Delete(int usersChoice);
    }
}