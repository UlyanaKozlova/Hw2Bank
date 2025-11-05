using BankApp.Activities.MenuItems.ModifyStorage.EditObjects.CertainEdits;
using BankApp.Services.OperationsService;

namespace BankApp.Activities.MenuItems.ModifyStorage.EditObjects
{
    public class MainMenuEdit(
        IOperationService operationService,
        EditCategory editCategory,
        EditBankAccount editBankAccount,
        EditOperation editOperation) : IMenuItem
    {
        public string Title => "Редактирование объекта.";

        public void Execute()
        {
            if (operationService.IsNotEmpty())
            {
                MenuExecutor.Start([
                    editCategory,
                    editBankAccount,
                    editOperation
                ], true);
            }
            else
            {
                Console.WriteLine("Список  пуст!");
            }
        }
    }
}