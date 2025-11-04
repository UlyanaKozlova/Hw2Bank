using BankApp.Activities.MenuItems.ModifyStorage.EditObjects.CertainEdits;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.ModifyStorage.EditObjects
{
    public class MainMenuEdit(
        ICategoryService categoryService,
        IBankAccountService bankAccountService,
        IOperationService operationService) : IMenuItem
    {
        public string Title => "Редактирование объекта.";

        public void Execute()
        {
            if (operationService.IsNotEmpty())
            {
                MenuExecutor.Start([
                    new EditCategory(categoryService),
                    new EditBankAccount(bankAccountService),
                    new EditOperation(operationService)
                ], true);
            }
            else
            {
                Console.WriteLine("Список  пуст!");
            }
        }
    }
}