using BankApp.Models;
using BankApp.Services;

namespace BankApp.Activities.MenuItems.Write
{
    public class WriteOperations (IOperationService operationService): WriteObjects
    {
        protected override string ObjectType => "операции";
        protected override List<IIdentifiable> Storage => operationService.GetAll().Cast<IIdentifiable>().ToList();
    }
}