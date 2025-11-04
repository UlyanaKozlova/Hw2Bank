using BankApp.Models;
using BankApp.Storages;

namespace BankApp.Activities.MenuItems.Write
{
    public class WriteOperations : WriteObjects
    {
        protected override string ObjectType => "Operations";
        protected override List<IIdentifiable> Storage => OperationsStorage.Storage.Cast<IIdentifiable>().ToList();
    }
}