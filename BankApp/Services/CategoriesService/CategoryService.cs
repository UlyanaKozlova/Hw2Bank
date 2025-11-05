using BankApp.Models;
using BankApp.Storages.CategoriesStorage;

namespace BankApp.Services.CategoriesService
{
    public class CategoryService(ICategoryStorage storage)
        : IdentifiableService<Category>(storage), ICategoryService;
}