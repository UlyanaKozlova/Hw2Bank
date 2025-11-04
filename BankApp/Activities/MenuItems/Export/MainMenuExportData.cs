using BankApp.Activities.MenuItems.Export.CertainExports;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.Export
{
    public class MainMenuExportData(ICategoryService categoryService,IBankAccountService bankAccountService, IOperationService operationService) : IMenuItem
    {
        public string Title => "Экспортировать объекты.";

        public void Execute()
        {
            if (operationService.IsNotEmpty())
            {
                MenuExecutor.Start([
                    new ExportCategories(categoryService),
                    new ExportOperations(operationService),
                    new ExportBankAccounts(bankAccountService)
                ]);
            }
            else
            {
                Console.WriteLine("Список  пуст!");
            }
        }
    }
}