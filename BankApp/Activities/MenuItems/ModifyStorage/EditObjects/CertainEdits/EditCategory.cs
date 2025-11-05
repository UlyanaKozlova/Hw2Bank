using BankApp.Models;
using BankApp.Services.CategoriesService;

namespace BankApp.Activities.MenuItems.ModifyStorage.EditObjects.CertainEdits
{
    /// <summary>
    ///     Подпункт меню для редактирования названия категории.
    /// </summary>
    public class EditCategory(ICategoryService categoryService) : EditIdentifiable<Category>
    {
        protected override string ObjectType => "название категории";
        protected override List<int> AllIds => categoryService.GerIds();
        protected override List<Category> Storage => categoryService.GetAll();

        protected override void Edit(int usersChoice)
        {
            Storage[usersChoice].Name = GetNewFieldChoice();
        }
    }
}