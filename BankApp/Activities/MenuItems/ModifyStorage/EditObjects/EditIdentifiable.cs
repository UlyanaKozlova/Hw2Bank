using Activities;
using BankApp.Activities.MenuItems.ModifyStorage;
using BankApp.Models;


namespace BankApp.Activities.MenuItems.Edit
{
    public abstract class EditIdentifiable<T> : Modifier<T>, IMenuItem where T : IIdentifiable
    {
        public string Title => $"Редактировать {ObjectType}.";
        public void Execute()
        {
            if (TryGetUsersChoice(out int usersChoice))
            {
                Edit(usersChoice-1);
            }
        }
        protected abstract void Edit(int usersChoice);
        protected string GetNewFieldChoice()
        {
            Console.Write($"Введите новое {ObjectType}: ");
            return Console.ReadLine()??"";
        }
    }
}