using BankApp.Models;
using DomainModel.Factories;

namespace DomainModel.Read.CertainTypes
{
    public class ReadFromCsv : ReadFromFile
    {
        protected override string FileType => "csv";

        protected override List<IIdentifiable> ParseData(string content, Factory creator)
        {
            string[] lines = content.Split('\n');
            List<IIdentifiable> res = [];
            for (int i = 1; i < lines.Length; i++)
            {
                try
                {
                    IIdentifiable obj = creator.FactoryMethod(lines[i].Split(','));
                    res.Add(obj);
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                }
            }

            return res;
        }
    }
}