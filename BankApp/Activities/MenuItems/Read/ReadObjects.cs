using Activities;
using Activities.MenuItems.Read;
using BankApp.ReadData;
using DomainModel.Factories;
using DomainModel.Read.CertainTypes;

namespace BankApp.all.MenuItems.Read.CertainTypes
{
    public abstract class ReadObjects : ICommand
    {
        protected abstract string ObjectType { get; }
        protected abstract Factory Factory { get; }
        public string Title => $"Импортировать {ObjectType}";

        public void Execute()
        {
            List<ICommand> mainMenuItems =
            [
                new ReadDataAdapter(Factory, new ReadFromCsv()),
                new ReadDataAdapter(Factory, new ReadFromJson()),
                new ReadDataAdapter(Factory, new ReadFromYaml()),
                new ReadDataAdapter(Factory, new ReadFromConsole()),
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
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
    public class ReadCategory : ReadObjects
    {
        protected override string ObjectType => "Categories";
        protected override Factory Factory => new CategoryFactory();
    }
    
    public class ReadBankAccount : ReadObjects
    {
        protected override string ObjectType => "Bank Accounts";
        protected override Factory Factory => new BankAccountFactory();
    }
    public class ReadOperation : ReadObjects
    {
        protected override string ObjectType => "Operations";
        protected override Factory Factory => new OperationFactory();
    }
    
}