using BankApp.Models;
using BankApp.Services.OperationsService;

namespace BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects.CertainDeletes
{
    public class DeleteOperation(IOperationService operationService) : DeleteIdentifiable<Operation>
    {
        protected override List<int> AllIds => operationService.GerIds();
        protected override List<Operation> Storage => operationService.GetAll();
        protected override string ObjectType => "операцию";

        protected override void Delete(int usersChoice)
        {
            operationService.Remove(usersChoice);
        }
    }
}