using BankApp.Models;
using DomainModel.Factories;
using DomainModel.Read.CertainTypes;

namespace BankApp.ReadData
{
    public class ReadFromYaml : ReadFromFile
    {
        protected override string FileType => "yaml";

        protected override List<IIdentifiable> ParseData(string content, Factory creator)
        {
            string[] lines = content.Split("- ");
            List<IIdentifiable> result = [];

            for (int i = 1; i < lines.Length; i++)
            {
                string[] currentInput = lines[i].Split('\n');
                List<string> currentArray = [];

                currentArray.AddRange(from t in currentInput
                    select t.Trim()
                    into currentLine
                    where currentLine.Length != 0
                    select currentLine.Split(':')[1].Trim());
                try
                {
                    IIdentifiable obj = creator.FactoryMethod(currentArray.ToArray());
                    result.Add(obj);
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                }
            }

            return result;
        }
    }
}