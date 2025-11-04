using BankApp.Storages;
using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Edit.CertainEdits
{
    public class EditOperation:EditIdentifiable<Operation>
    {
        protected override string ObjectType => "описание операции";
        protected override List<int> AllIds => OperationsStorage.Ids.ToList();
        protected override List<Operation> Storage => OperationsStorage.Storage.ToList();
        protected override void Edit(int usersChoice)
        {
            Storage[usersChoice].Description = GetNewFieldChoice();
        }
    }
}