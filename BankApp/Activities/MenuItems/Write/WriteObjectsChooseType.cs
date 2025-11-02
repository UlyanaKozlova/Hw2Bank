using Activities;
using BankApp.Activities.MenuItems.Write;

namespace BankApp.all.MenuItems.Write
{
    public class WriteObjectsChooseType : IMenuItem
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