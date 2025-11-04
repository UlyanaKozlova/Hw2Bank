using BankApp.Activities.MenuItems.Analytics.Counters;
using BankApp.Activities.MenuItems.Analytics.Filters;
using BankApp.Activities.MenuItems.Export;
using BankApp.Activities.MenuItems.ModifyStorage.DeleteObjects;
using BankApp.Activities.MenuItems.ModifyStorage.EditObjects;
using BankApp.Activities.MenuItems.ModifyStorage.Read;
using BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders;

namespace BankApp.Activities
{
    public class MainMenu(
        ReadAllData readAllData,
        MainMenuReadData readData,
        MainMenuEdit edit,
        MainMenuDelete delete,
        MainMenuFilters filters,
        MainMenuCountings countings,
        MainMenuExportData exportData)
    {
        public void ShowMainMenu()
        {
            MenuExecutor.Start([
                readAllData,
                readData,
                edit,
                delete,
                filters,
                countings,
                exportData,
            ], false, false);
        }
    }
}