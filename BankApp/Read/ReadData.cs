using DataProducers.ReadData;
using DomainModel.Factories;
using System.Security;

namespace BankApp.Read
{
    public abstract class ReadData : IReadData
    {
        public string Title => $"Импортировать данные из {FileType}.";
        protected abstract string FileType { get; }

        public void Read(IFactory factory)
        {
            try
            {
                string content = ReadAllContent(factory);
                ParseData(content, factory);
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

        
        
        protected abstract string ReadAllContent(IFactory creator);
        protected abstract void ParseData(string content, IFactory factory);
    }
}