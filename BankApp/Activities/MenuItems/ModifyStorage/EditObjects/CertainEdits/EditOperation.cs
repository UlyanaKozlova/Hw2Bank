using BankApp.Services;
using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Edit.CertainEdits
{
    public class EditOperation(IOperationService operationService):EditIdentifiable<Operation>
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