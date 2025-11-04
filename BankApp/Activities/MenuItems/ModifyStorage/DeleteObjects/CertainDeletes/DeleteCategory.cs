using BankApp.Services;
using BankApp.Storages;
using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Delete.CertainDeletes
{
    public class DeleteCategory(ICategoryService categoryService, IOperationService operationService):DeleteIdentifiable<Category>
    {
        protected override List<int> AllIds => categoryService.GerIds();
        protected override List<Category> Storage => categoryService.GetAll();
        protected override string ObjectType => "категорию";
        protected override void Delete(int usersChoice)
        {
            operationService.RemoveByCategoryId(usersChoice);
            categoryService.Remove(usersChoice);
        }
    }
}