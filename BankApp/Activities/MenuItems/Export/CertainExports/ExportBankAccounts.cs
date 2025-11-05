using BankApp.Activities.MenuItems.Export.Adapter;
using BankApp.Models;
using BankApp.Services.BankAccountsService;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Export.CertainExports
{
    public class ExportBankAccounts(
        IExportStorageAdapterFactory adapterFactory,
        CsvWriter csvWriter,
        JsonWriter jsonWriter,
        YamlWriter yamlWriter,
        ConsoleWriter consoleWriter,
        IBankAccountService bankAccountService)
        : ExportObjects(adapterFactory, csvWriter, jsonWriter, yamlWriter, consoleWriter)
    {
        protected override string ObjectType => "банковские аккаунты";
        protected override List<IIdentifiable> Storage => bankAccountService.GetAll().Cast<IIdentifiable>().ToList();
    }
}