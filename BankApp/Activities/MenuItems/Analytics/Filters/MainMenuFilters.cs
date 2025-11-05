using BankApp.Activities.MenuItems.Analytics.Filters.CertainFilters;
using BankApp.Models;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.Analytics.Filters
{
    public class MainMenuFilters(
        IOperationService operationService,
        FilterByType  filterByType,
        FilterByCategories  filterByCategories,
        FilterByBankAccounts  filterByBankAccounts)
        : IMenuItem
    {
        public string Title => "Фильтрация.";

        public void Execute()
        {
            if (operationService.IsNotEmpty())
            {
                List<Operation> operations = operationService.GetAll();

                MenuExecutor.Start([
                    CreateFilterOperations(operations, filterByType),
                    CreateFilterOperations(operations, filterByCategories),
                    CreateFilterOperations(operations, filterByBankAccounts),
                    CreateFilterOperations(operations, filterByType, filterByCategories),
                    CreateFilterOperations(operations, filterByType, filterByBankAccounts),
                    CreateFilterOperations(operations, filterByCategories, filterByBankAccounts),
                    CreateFilterOperations(operations, filterByType, filterByCategories, filterByBankAccounts)
                ]);
            }
            else
            {
                Console.WriteLine("Список пуст!");
            }
        }

        private Filter CreateFilterOperations(List<Operation> operations, params IFilter[] strategies)
        {
            return new Filter(operations, strategies);
        }
    }
}