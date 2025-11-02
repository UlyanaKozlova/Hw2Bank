using Activities;

namespace BankApp.Activities.MenuItems.Read
{
    public class MainMenuReadDate : IMenuItem
    {
        public string Title =>
            "Добавить данные. Важно сначала импортировать категории и банковские аккаунты, а уже потом операции.";

        public void Execute()
        {
            List<IMenuItem> mainMenuItems =
            [
                new SubMenuReadCategory(),
                new SubMenuReadBankAccount(),
                new SubMenuReadOperation(),
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
}