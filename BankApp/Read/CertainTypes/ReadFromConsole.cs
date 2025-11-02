using BankApp.Models;
using BankApp.Read;
using DomainModel.Factories;

namespace DomainModel.Read.CertainTypes
{
    public class ReadFromConsole : ReadData
    {
        protected override string FileType => "Console";

        protected override string ReadAllContent(Factory creator)
        {
            string result = string.Empty;
            foreach (string field in creator.Fields)
            {
                Console.Write($"Введите поле {field}: ");
                result += Console.ReadLine() + " ";
            }

            return result;
        }

        protected override List<IIdentifiable> ParseData(string content, Factory creator)
        {
            List<IIdentifiable> res = [];

            try
            {
                IIdentifiable obj = creator.FactoryMethod(content.Trim().Split(' '));
                res.Add(obj);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }

            return res;
        }
    }
}