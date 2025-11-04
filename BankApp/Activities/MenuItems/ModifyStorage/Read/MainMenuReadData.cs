using Activities;
using BankApp.Services;
using DomainModel.Factories;

namespace BankApp.Activities.MenuItems.Read
{
    public class MainMenuReadData (ICategoryFactory categoryFactory, IBankAccountFactory bankAccountFactory, IOperationFactory operationFactory) : IMenuItem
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