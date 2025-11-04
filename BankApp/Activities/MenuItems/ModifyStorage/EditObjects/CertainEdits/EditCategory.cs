using BankApp.Storages;
using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Edit.CertainEdits
{
    public class EditCategory:EditIdentifiable<Category>
    {
        protected override string ObjectType => "название категории";
        protected override List<int> AllIds => CategoriesStorage.Ids.ToList();
        protected override List<Category> Storage => CategoriesStorage.Storage.ToList();
        protected override void Edit(int usersChoice)
        {
            Storage[usersChoice].Name = GetNewFieldChoice();
        }
    }
}