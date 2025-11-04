using BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects.CertainDeletes;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects
{
    public class MainMenuDelete(
        ICategoryService categoryService,
        IBankAccountService bankAccountService,
        IOperationService operationService) : IMenuItem
    {
        public string Title => "Удаление объекта.";

        public void Execute()
        {
            if (operationService.IsNotEmpty())
            {
                MenuExecutor.Start([
                    new DeleteCategory(categoryService, operationService),
                    new DeleteBankAccount(bankAccountService, operationService),
                    new DeleteOperation(operationService)
                ], true);
            }
            else
            {
                Console.WriteLine("Список  пуст!");
            }
        }
    }
}