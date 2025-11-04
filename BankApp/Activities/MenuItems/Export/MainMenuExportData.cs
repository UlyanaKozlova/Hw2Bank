using Activities;
using BankApp.Services;

namespace BankApp.Activities.MenuItems.Write
{
    public class MainMenuExportData(ICategoryService categoryService,IBankAccountService bankAccountService, IOperationService operationService) : IMenuItem
    {
        public string Title => "Экспортировать объекты.";

        public void Execute()
        {
            MenuExecutor.Start([
                new WriteCategories(categoryService),
                new WriteOperations(operationService),
                new WriteBankAccounts(bankAccountService)
            ]);
        }
    }
}