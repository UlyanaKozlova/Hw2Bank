using Activities;
using BankApp.Activities.MenuItems.Filters.CertainFilters;
using BankApp.Activities.MenuItems.Filters.Interfaces;
using BankApp.Storages;
using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Filters
{
    public class MainMenuFilters: IMenuItem
    {
        public string Title => "Фильтровать операции";
    
        public void Execute()
        {
            List<Operation> operations = OperationsStorage.Storage;
        
            List<IMenuItem> menuItems =
            [
                CreateFilterOperations(operations, new FilterByType()),
                CreateFilterOperations(operations, new FilterByCategories()),
                CreateFilterOperations(operations, new FilterByBankAccounts()),
                CreateFilterOperations(operations, new FilterByType(), new FilterByCategories()),
                CreateFilterOperations(operations, new FilterByType(), new FilterByBankAccounts()),
                CreateFilterOperations(operations, new FilterByCategories(), new FilterByBankAccounts()),
                CreateFilterOperations(operations, new FilterByType(), new FilterByCategories(), new FilterByBankAccounts()),
                new ExitSubMenu()
            ];
        
            Menu menu = new(menuItems);
            menu.Show();
        }
    
        private FilterOperations CreateFilterOperations(List<Operation> operations, params IFilter[] strategies)
        {
            IFilter[] newStrategies = strategies.Select(s =>
            {
                return s switch
                {
                    FilterByType => new FilterByType(),
                    FilterByCategories => new FilterByCategories(),
                    FilterByBankAccounts => new FilterByBankAccounts(),
                    _ => s
                };
            }).ToArray();
            return new FilterOperations(operations, newStrategies);
        }
    }
}