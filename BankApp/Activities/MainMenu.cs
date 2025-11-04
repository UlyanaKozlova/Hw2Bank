using BankApp.Activities.MenuItems.Analytics.Countings;
using BankApp.Activities.MenuItems.Delete;
using BankApp.Activities.MenuItems.Edit;
using BankApp.Activities.MenuItems.Filters;
using BankApp.Activities.MenuItems.Read;
using BankApp.Activities.MenuItems.Write;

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