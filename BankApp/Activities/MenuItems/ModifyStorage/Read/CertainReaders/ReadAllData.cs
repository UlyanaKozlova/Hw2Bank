using BankApp.Factories.Interfaces;
using BankApp.Read.CertainTypes;

namespace BankApp.Activities.MenuItems.ModifyStorage.Read.CertainReaders
{
    public class ReadAllData : IMenuItem
    {
        private readonly IBankAccountFactory _bankAccountFactory;
        private readonly ICategoryFactory _categoryFactory;
        private readonly IOperationFactory _operationFactory;
        private readonly ReadFromCsv _readFromCsv;

        public ReadAllData(IBankAccountFactory bankAccountFactory,
            ICategoryFactory categoryFactory,
            IOperationFactory operationFactory,
            ReadFromCsv readFromCsv)
        {
            _bankAccountFactory = bankAccountFactory;
            _categoryFactory = categoryFactory;
            _operationFactory = operationFactory;
            _readFromCsv = readFromCsv;
        }

        public string Title => "Чтение всех данных из файлов по умолчанию.";

        public void Execute()
        {
            new ReadDataAdapter(_categoryFactory, _readFromCsv).Execute();
            new ReadDataAdapter(_bankAccountFactory, _readFromCsv).Execute();
            new ReadDataAdapter(_operationFactory, _readFromCsv).Execute();
        }
    }
}