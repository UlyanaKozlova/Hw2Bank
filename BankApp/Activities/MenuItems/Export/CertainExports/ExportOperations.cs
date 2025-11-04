using BankApp.Models;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.Export.CertainExports
{
    public class ExportOperations (IOperationService operationService): ExportObjects
    {
        protected override string ObjectType => "операции";
        protected override List<IIdentifiable> Storage => operationService.GetAll().Cast<IIdentifiable>().ToList();
    }
}