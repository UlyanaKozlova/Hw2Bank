using BankApp.Models;

namespace BankApp.Activities.MenuItems.ModifyStorage.EditObjects
{
    public abstract class EditIdentifiable<T> : Modifier<T>, IMenuItem where T : IIdentifiable
    {
        public string Title => $"Редактировать {ObjectType}";

        public void Execute()
        {
            if (TryGetUsersChoice(out int usersChoice))
            {
                try
                {
                    Edit(usersChoice);
                    Console.WriteLine("Объект успешно отредактирован!");
                }
                catch (ArgumentException x)
                {
                    Console.WriteLine(x.Message);
                }
            }
        }

        protected abstract void Edit(int usersChoice);

        protected string GetNewFieldChoice()
        {
            Console.Write($"Введите новое {ObjectType}: ");
            return Console.ReadLine() ?? "";
        }
    }
}