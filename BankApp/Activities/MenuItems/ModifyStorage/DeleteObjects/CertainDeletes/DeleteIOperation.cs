using BankApp.Storages;
using DomainModel.Models;

namespace BankApp.Activities.MenuItems.Delete.CertainDeletes
{
    public class DeleteIOperation: DeleteIdentifiable<Operation>
    {
        protected override List<int> AllIds => OperationsStorage.Ids.ToList();
        protected override List<Operation> Storage => OperationsStorage.Storage;
        protected override string ObjectType => "операцию";
        protected override void Delete(int usersChoice)
        {
            OperationsStorage.Remove(usersChoice);
        }
    }
}