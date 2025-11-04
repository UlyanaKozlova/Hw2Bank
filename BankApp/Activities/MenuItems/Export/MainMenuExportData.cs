using Activities;

namespace BankApp.Activities.MenuItems.Write
{
    public class MainMenuExportData : IMenuItem
    {
        public string Title => "Экспортировать объекты.";

        public void Execute()
        {
            MenuExecutor.Start([
                new WriteCategories(),
                new WriteOperations(),
                new WriteBankAccounts()
            ]);
        }
    }
}