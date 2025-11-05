using BankApp.Models;
using BankApp.Services.CategoriesService;
using BankApp.Services.OperationsService;

namespace BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects.CertainDeletes
{
    public class DeleteCategory(ICategoryService categoryService, IOperationService operationService)
        : DeleteIdentifiable<Category>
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