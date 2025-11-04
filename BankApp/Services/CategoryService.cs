using BankApp.Models;
using BankApp.Services.Interfaces;
using BankApp.Storages;

namespace BankApp.Services
{
    public class CategoryService(IdentifiableStorage<Category> storage)
        : IdentifiableService<Category>(storage), ICategoryService;
}