using BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders;
using BankApp.Factories.Interfaces;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read
{
    public class MainMenuReadData(
        ICategoryFactory categoryFactory,
        IBankAccountFactory bankAccountFactory,
        IOperationFactory operationFactory) : IMenuItem
    {
        public string Title =>
            "Добавить данные. Важно сначала импортировать категории и банковские аккаунты, а уже потом операции.";

        public void Execute()
        {
            MenuExecutor.Start([
                new ReadCategory(categoryFactory),
                new ReadBankAccount(bankAccountFactory),
                new ReadOperation(operationFactory)
            ]);
        }
    }
}