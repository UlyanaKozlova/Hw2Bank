using Activities;

namespace BankApp.Activities.MenuItems.Read
{
    public class MainMenuReadData : IMenuItem
    {
        public string Title =>
            "Добавить данные. Важно сначала импортировать категории и банковские аккаунты, а уже потом операции.";

        public void Execute()
        {
            MenuExecutor.Start([
                new ReadCategory(),
                new ReadBankAccount(),
                new ReadOperation()
            ]);
        }
    }
}