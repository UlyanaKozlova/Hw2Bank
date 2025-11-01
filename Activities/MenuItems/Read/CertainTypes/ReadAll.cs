using Activities.MenuItems.Read;
using DomainModel.Factories;
using DomainModel.Read.CertainTypes;

namespace Activities.AllOperations
{
    public class ReadAll : ICommand
    {
        public string Title => "Прочитать сразу все данные из файлов.";

        public void Execute()
        {
            new ReadDataAdapter(new CategoryFactory(), new ReadFromCsv()).Execute();
            new ReadDataAdapter(new BankAccountFactory(), new ReadFromCsv()).Execute();
            new ReadDataAdapter(new OperationFactory(), new ReadFromCsv()).Execute();
        }
    }
}