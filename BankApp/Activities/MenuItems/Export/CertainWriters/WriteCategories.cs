using BankApp.Models;
using BankApp.Services;

namespace BankApp.Activities.MenuItems.Write
{
    public class WriteCategories (ICategoryService categoryService) : WriteObjects
    {
        protected override string ObjectType => "категории";
        protected override List<IIdentifiable> Storage => categoryService.GetAll().Cast<IIdentifiable>().ToList();
    }
}