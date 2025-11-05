using BankApp.Activities.MenuItems.Export.CertainExports;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.Export
{
    public class MainMenuExportData(
        IOperationService operationService,
        ExportCategories exportCategories,
        ExportBankAccounts exportBankAccounts,
        ExportOperations exportOperations) : IMenuItem
    {
        public string Title => "Экспортировать объекты.";

        public void Execute()
        {
            if (operationService.IsNotEmpty())
            {
                MenuExecutor.Start([
                    exportCategories,
                    exportBankAccounts,
                    exportOperations
                ]);
            }
            else
            {
                Console.WriteLine("Список  пуст!");
            }
        }
    }
}