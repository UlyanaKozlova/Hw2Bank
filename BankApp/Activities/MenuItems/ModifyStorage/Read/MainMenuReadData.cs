using BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders;
using BankApp.Factories.Interfaces;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read
{
    public class MainMenuReadData(
        ReadCategory readCategory,     
        ReadBankAccount readBankAccount, 
        ReadOperation readOperation)
        : IMenuItem
    {
        public string Title =>
            "Добавить данные. Важно сначала импортировать категории и банковские аккаунты, а уже потом операции.";

        public void Execute()
        {
            MenuExecutor.Start([
                readCategory,
                readBankAccount,
                readOperation
            ]);
        }
    }
}