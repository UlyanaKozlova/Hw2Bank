using BankApp.Storages;
using DomainModel.Models;

namespace BankApp.Services
{
    public class CategoryService(IdentifiableStorage<Category> storage)
        : IdentifiableService<Category>(storage), ICategoryService;
}