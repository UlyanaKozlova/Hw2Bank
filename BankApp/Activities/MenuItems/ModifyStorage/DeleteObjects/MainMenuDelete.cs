using Activities;
using BankApp.Activities.MenuItems.Delete.CertainDeletes;
using BankApp.Services;

namespace BankApp.Activities.MenuItems.Delete
{
    public class MainMenuDelete(ICategoryService categoryService, IBankAccountService bankAccountService, IOperationService operationService): IMenuItem
    {
        public string Title => "Удаление объекта.";
        public void Execute()
        {
            MenuExecutor.Start([
                new DeleteCategory(categoryService, operationService),
                new DeleteBankAccount(bankAccountService, operationService),
                new DeleteOperation(operationService)
            ], true);
        }
    }
}