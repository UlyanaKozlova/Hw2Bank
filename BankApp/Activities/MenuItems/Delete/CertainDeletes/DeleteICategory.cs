using BankApp.Storages;
using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Delete.CertainDeletes
{
    public class DeleteICategory:DeleteIdentifiable<Category>
    {
        protected override List<int> AllIds => CategoriesStorage.Ids.ToList();
        protected override List<Category> Storage => CategoriesStorage.Storage.ToList();
        protected override string ObjectType => "категорию";
        protected override void Delete(int usersChoice)
        {
            OperationsStorage.RemoveByCategoryId(usersChoice);
            CategoriesStorage.Remove(usersChoice);
        }
    }
}