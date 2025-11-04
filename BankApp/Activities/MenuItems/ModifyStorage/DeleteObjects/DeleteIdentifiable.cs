using Activities;
using BankApp.Activities.MenuItems.ModifyStorage;
using BankApp.Models;

namespace BankApp.Activities.MenuItems.Delete
{
    public abstract class DeleteIdentifiable<T>:Modifier<T>,IMenuItem where T:IIdentifiable
    {
        public string Title => $"Удалить {ObjectType}.";
        public void Execute()
        {
            if (TryGetUsersChoice(out int usersChoice))
            {
                Delete(usersChoice);
            } 
        }

        protected abstract void Delete(int usersChoice);
    }
}