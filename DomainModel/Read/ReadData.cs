using BankApp.Models;
using BankApp.Storages;
using DataProducers.ReadData;
using DomainModel.Factories;
using DomainModel.Models;
using DomainModel.Storages;
using System.Security;

namespace DomainModel.Read
{
    public abstract class ReadData : IReadData
    {
        protected abstract string FileType { get; }
        public string Title => "Экспортировать данные из " + FileType;

        public void Read(Factory factory)
        {
            try
            {
                string content = ReadAllContent(factory);
                List<IIdentifiable> parsedData = ParseData(content, factory);
                UpdateStorages(parsedData);
            }
            catch (Exception x) when (x is DirectoryNotFoundException or IOException or UnauthorizedAccessException
                                          or NotSupportedException or SecurityException)
            {
                Console.WriteLine("Problem with export" + x.Message);
            }
            catch (NullReferenceException x)
            {
                Console.WriteLine(x.Message);
            }
        }

        protected abstract string ReadAllContent(Factory creator);
        protected abstract List<IIdentifiable> ParseData(string content, Factory creator);

        private void UpdateStorages(List<IIdentifiable> parsedData)
        {
            if (parsedData.Count == 0)
            {
                throw new NullReferenceException("No data is parsed!");
            }

            IIdentifiable firstItem = parsedData.First();

            switch (firstItem)
            {
                case Category:
                    CategoriesStorage.UpdateStorage(parsedData.Cast<Category>().ToList());
                    break;
                case BankAccount:
                    BankAccountsStorage.UpdateStorage(parsedData.Cast<BankAccount>().ToList());
                    break;
                case Operation:
                    OperationsStorage.UpdateStorage(parsedData.Cast<Operation>().ToList());
                    break;
                // todo мб общее хранилище стореджей и вызывать какой-то из них
            }
        }
    }
}