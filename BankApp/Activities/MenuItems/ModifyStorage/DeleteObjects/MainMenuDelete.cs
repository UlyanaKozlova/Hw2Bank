using BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects.CertainDeletes;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects
{
    public class MainMenuDelete(
        IOperationService operationService,
        DeleteCategory deleteCategory,
        DeleteBankAccount deleteBankAccount,
        DeleteOperation deleteOperation) : IMenuItem
    {
        public string Title => "Удаление объекта.";

        public void Execute()
        {
            if (operationService.IsNotEmpty())
            {
                MenuExecutor.Start([
                    deleteCategory,
                    deleteBankAccount,
                    deleteOperation
                ], true);
            }
            else
            {
                Console.WriteLine("Список  пуст!");
            }
        }
    }
}