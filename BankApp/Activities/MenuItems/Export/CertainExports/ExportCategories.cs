using BankApp.Models;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.Export.CertainExports
{
    public class ExportCategories(ICategoryService categoryService) : ExportObjects
    {
        protected override string ObjectType => "категории";
        protected override List<IIdentifiable> Storage => categoryService.GetAll().Cast<IIdentifiable>().ToList();
    }
}