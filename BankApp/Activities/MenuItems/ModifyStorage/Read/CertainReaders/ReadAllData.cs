using Activities;
using DomainModel.Factories;
using DomainModel.Read.CertainTypes;

namespace BankApp.Activities.MenuItems.Read
{
    public class ReadAllData : IMenuItem
    {
        public string Title => "Чтение всех данных из файлов по умолчанию.";

        public void Execute()
        {
            new ReadDataAdapter(new CategoryFactory(), new ReadFromCsv()).Execute();
            new ReadDataAdapter(new BankAccountFactory(), new ReadFromCsv()).Execute();
            new ReadDataAdapter(new OperationFactory(), new ReadFromCsv()).Execute();
        }
    }
}