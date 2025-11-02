using Activities;
using BankApp.Models;
using BankApp.Storages;
using BankApp.WriteData.CertainTypes;

namespace BankApp.Activities.MenuItems.Write
{
    public abstract class WriteObjects : IMenuItem
    {
        public string Title => $"Экспортировать {ObjectType}.";
        protected abstract string ObjectType { get; }
        protected abstract List<IIdentifiable> Storage { get; }
        public void Execute()
        {
            List<IMenuItem> mainMenuItems =
            [
                new WriteStorageAdapter(new CsvWriter(), Storage),
                new WriteStorageAdapter(new JsonWriter(), Storage),
                new WriteStorageAdapter(new YamlWriter(), Storage),
                new WriteStorageAdapter(new ConsoleWriter(), Storage),
                new ExitSubMenu()
            ];
            Menu mainMenu = new(mainMenuItems);
            mainMenu.Show(); // todo че с меню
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