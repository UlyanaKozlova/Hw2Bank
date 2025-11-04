using Activities;
using DomainModel.Factories;
using DomainModel.Read.CertainTypes;

namespace BankApp.Activities.MenuItems.Read
{
    public class ReadAllData(
       IBankAccountFactory bankAccountFactory, ICategoryFactory categoryFactory, IOperationFactory operationFactory) : IMenuItem
    {
        public string Title => "Чтение всех данных из файлов по умолчанию.";

        public void Execute()
        {
            new ReadDataAdapter(categoryFactory, new ReadFromCsv()).Execute();
            new ReadDataAdapter(bankAccountFactory, new ReadFromCsv()).Execute();
            new ReadDataAdapter(operationFactory, new ReadFromCsv()).Execute();//todo диай 
        }
    }
}