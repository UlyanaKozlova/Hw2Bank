using Activities;
using Activities.ImportExport.Write;
using BankApp.Models;
using BankApp.Storages;
using DomainModel.Storages;
using DomainModel.WriteData;

namespace BankApp.all.MenuItems.Write
{
    public abstract class WriteObjects : ICommand
    {
        protected abstract string ObjectType { get; }
        protected abstract List<IIdentifiable> Storage { get; }
        public string Title => $"Экспортировать {ObjectType}.";

        public void Execute()
        {
            List<ICommand> mainMenuItems =
            [
                new WriteDataAdapter(new CsvWriter(), Storage),
                new WriteDataAdapter(new JsonWriter(), Storage),
                new WriteDataAdapter(new YamlWriter(), Storage),
                new WriteDataAdapter(new ConsoleWriter(), Storage),
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show();
        }
    }
    
    
    public class WriteCategories : WriteObjects
    {
        protected override string ObjectType => "Categories";
        protected override List<IIdentifiable> Storage => CategoriesStorage.Storage.Cast<IIdentifiable>().ToList();
    }
    public class WriteBankAccounts : WriteObjects
    {
        protected override string ObjectType => "Bank Accounts";
        protected override List<IIdentifiable> Storage => BankAccountsStorage.Storage.Cast<IIdentifiable>().ToList();
    }
    public class WriteOperations : WriteObjects
    {
        protected override string ObjectType => "Operations";
        protected override List<IIdentifiable> Storage => OperationsStorage.Storage.Cast<IIdentifiable>().ToList();
    }
}