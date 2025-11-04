using Activities;
using BankApp.Activities.MenuItems.Edit.CertainEdits;
using BankApp.Services;

namespace BankApp.Activities.MenuItems.Edit
{
    public class MainMenuEdit (ICategoryService categoryService, IBankAccountService bankAccountService, IOperationService operationService) : IMenuItem
    {
        public string Title => "Редактирование объекта.";
        public void Execute()
        {
            MenuExecutor.Start([
                new EditCategory(categoryService),
                new EditBankAccount(bankAccountService),
                new EditOperation(operationService)
            ], true);
        }
    }
}