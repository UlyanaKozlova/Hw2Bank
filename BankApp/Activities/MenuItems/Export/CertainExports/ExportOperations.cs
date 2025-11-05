using BankApp.Activities.MenuItems.Export.Adapter;
using BankApp.Models;
using BankApp.Services.OperationsService;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Export.CertainExports
{
    public class ExportOperations(
        IExportStorageAdapterFactory adapterFactory,
        CsvWriter csvWriter,
        JsonWriter jsonWriter,
        YamlWriter yamlWriter,
        ConsoleWriter consoleWriter,
        IOperationService operationService)
        : ExportObjects(adapterFactory, csvWriter, jsonWriter, yamlWriter, consoleWriter)
    {
        protected override string ObjectType => "операции";
        protected override List<IIdentifiable> Storage => operationService.GetAll().Cast<IIdentifiable>().ToList();
    }
}