using Activities.AllOperations;
using Activities.ImportExport;
using Activities.MenuItems.Write;

namespace Activities
{
    public class MainMenu
    {
        public static void ShowMainMenu()
        {
            List<ICommand> mainMenuItems =
            [
                new ReadAll(),
                new ChooseReadType(),
                new ChooseWriteType(),
                new ExitMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}