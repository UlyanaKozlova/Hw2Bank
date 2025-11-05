using BankApp.Activities.MenuItems.Analytics.Adapter;
using BankApp.Activities.MenuItems.Analytics.Filters.CertainFilters;
using BankApp.Models;
using BankApp.Services.OperationsService;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Analytics.Filters
{
    public class MainMenuFilters(
        IOperationService operationService,
        FilterByType filterByType,
        FilterByCategories filterByCategories,
        FilterByBankAccounts filterByBankAccounts,
        IExportAnalyticsAdapterFactory adapterFactory,
        CsvWriter csvWriter,
        JsonWriter jsonWriter,
        YamlWriter yamlWriter,
        ConsoleWriter consoleWriter)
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
            return new Filter(
                operations,
                adapterFactory,
                csvWriter,
                jsonWriter,
                yamlWriter,
                consoleWriter,
                strategies);
        }
    }
}