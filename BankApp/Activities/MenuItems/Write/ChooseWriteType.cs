using Activities;

namespace BankApp.all.MenuItems.Write
{
    public class ChooseWriteType : ICommand
    {
        public string Title => "Экспортировать объекты.";


        public void Execute()
        {
            List<ICommand> mainMenuItems =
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