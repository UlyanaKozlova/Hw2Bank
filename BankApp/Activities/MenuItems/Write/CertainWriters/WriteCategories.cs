using BankApp.Models;
using BankApp.Storages;

namespace BankApp.Activities.MenuItems.Write
{
    public class WriteCategories : WriteObjects
    {
        protected override string ObjectType => "Categories";
        protected override List<IIdentifiable> Storage => CategoriesStorage.Storage.Cast<IIdentifiable>().ToList();
    }
}