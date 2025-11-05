using BankApp.Activities.MenuItems.ModifyStorage.Read.Adapter;
using BankApp.Factories.BankAccountsFactory;
using BankApp.Factories.CategoriesFactory;
using BankApp.Factories.OperationsFactory;
using BankApp.Read.CertainTypes;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders
{
    /// <summary>
    ///     Пункт можно использовать для первоначального экспорта всех данных.
    /// </summary>
    public class ReadAllData(
        IBankAccountFactory bankAccountFactory,
        ICategoryFactory categoryFactory,
        IOperationFactory operationFactory,
        IReadDataAdapterFactory adapterFactory,
        ReadFromCsv readFromCsv)
        : IMenuItem
    {
        public string Title => "Чтение всех данных из файлов по умолчанию.";

        public void Execute()
        {
            adapterFactory.Create(categoryFactory, readFromCsv).Execute();
            adapterFactory.Create(bankAccountFactory, readFromCsv).Execute();
            adapterFactory.Create(operationFactory, readFromCsv).Execute();

            Console.WriteLine("Чтение всех данных из файлов по умолчанию успешно произведено!");
        }
    }
}