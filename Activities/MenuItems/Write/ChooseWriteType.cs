using Activities.ImportExport.Write;
using Activities.ImportExport.Write.CertainTypes;

namespace Activities.MenuItems.Write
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