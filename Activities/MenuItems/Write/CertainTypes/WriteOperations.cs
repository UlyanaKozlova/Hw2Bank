using Activities.MenuItems.Write.CertainTypes;
using BankApp.Models;
using DomainModel.Storages;

namespace Activities.ImportExport.Write
{
    public class WriteOperations : WriteObjects
    {
        protected override string ObjectType => "Operations";
        protected override List<IIdentifiable> Storage => OperationsStorage.Storage.Cast<IIdentifiable>().ToList();
    }
}