using Activities;
using BankApp.Activities.MenuItems.Filters.CertainFilters;
using BankApp.Services;
using BankApp.Storages;
using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Filters
{
    public class MainMenuFilters(ICategoryService categoryService, IBankAccountService bankAccountService, IOperationService operationService): IMenuItem
    {
        public string Title => "Фильтрация.";
    
        public void Execute()
        {
            List<Operation> operations = operationService.GetAll();
            
            MenuExecutor.Start([CreateFilterOperations(operations, new FilterByType()),
                CreateFilterOperations(operations, new FilterByCategories(categoryService)),
                CreateFilterOperations(operations, new FilterByBankAccounts(bankAccountService)),
                CreateFilterOperations(operations, new FilterByType(), new FilterByCategories(categoryService)),
                CreateFilterOperations(operations, new FilterByType(), new FilterByBankAccounts(bankAccountService)),
                CreateFilterOperations(operations, new FilterByCategories(categoryService), new FilterByBankAccounts(bankAccountService)),
                CreateFilterOperations(operations, new FilterByType(), new FilterByCategories(categoryService), new FilterByBankAccounts(bankAccountService))]);
        }
    
        private Filter CreateFilterOperations(List<Operation> operations, params IFilter[] strategies)
        {
            IFilter[] newStrategies = strategies.Select(s =>
            {
                return s switch
                {
                    FilterByType => new FilterByType(),
                    FilterByCategories => new FilterByCategories(categoryService),
                    FilterByBankAccounts => new FilterByBankAccounts(bankAccountService),
                    _ => s
                };
            }).ToArray();
            return new Filter(operations, newStrategies);
        }
    }
}