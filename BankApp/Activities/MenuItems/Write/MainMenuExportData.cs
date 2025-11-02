using Activities;

namespace BankApp.Activities.MenuItems.Write
{
    public class MainMenuExportData : IMenuItem
    {
        public string Title => "Экспортировать объекты.";
        public void Execute()
        {
            List<IMenuItem> mainMenuItems =
            [
                new WriteCategories(),
                new WriteOperations(),
                new WriteBankAccounts(),
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}