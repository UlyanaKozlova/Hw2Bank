using BankApp.Services;
using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Delete.CertainDeletes
{
    public class DeleteOperation(IOperationService operationService): DeleteIdentifiable<Operation>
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