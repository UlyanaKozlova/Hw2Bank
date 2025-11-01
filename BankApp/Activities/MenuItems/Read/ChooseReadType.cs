using Activities;
using BankApp.all.MenuItems.Read.CertainTypes;

namespace BankApp.all.MenuItems.Read
{
    public class ChooseReadType : ICommand
    {
        public string Title =>
            "Добавить данные. Важно сначала импортировать категории и банковские аккаунты, а уже потом операции.";

        public void Execute()
        {
            List<ICommand> mainMenuItems =
            [
                new ReadCategory(),
                new ReadBankAccount(),
                new ReadOperation(),
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}