using BankApp.Read;
using DomainModel.Factories;

namespace DomainModel.Read.CertainTypes
{
    public class ReadFromConsole : ReadData
    {
        protected override string FileType => "Console";

        protected override string ReadAllContent(IFactory creator)
        {
            string result = string.Empty;
            foreach (string field in creator.Fields)
            {
                Console.Write($"Введите поле {field}: ");
                result += Console.ReadLine() + " ";
            }

            return result;
        }

        protected override void ParseData(string content, IFactory creator)
        {
            try
            {
               creator.FactoryMethod(content.Trim().Split(' '));
               
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}