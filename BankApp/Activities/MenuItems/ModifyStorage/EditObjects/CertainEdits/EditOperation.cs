using BankApp.Models;
using BankApp.Services.OperationsService;

namespace BankApp.Activities.MenuItems.ModifyStorage.EditObjects.CertainEdits
{
    /// <summary>
    ///     Подпункт меню для редактирования описания операции.
    /// </summary>
    public class EditOperation(IOperationService operationService) : EditIdentifiable<Operation>
    {
        protected override string ObjectType => "описание операции";
        protected override List<int> AllIds => operationService.GerIds();
        protected override List<Operation> Storage => operationService.GetAll();

        protected override void Edit(int usersChoice)
        {
            Storage[usersChoice].Description = GetNewFieldChoice();
        }
    }
}