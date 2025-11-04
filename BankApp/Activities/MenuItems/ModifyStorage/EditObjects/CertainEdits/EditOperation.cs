using BankApp.Models;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.ModifyStorage.EditObjects.CertainEdits
{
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