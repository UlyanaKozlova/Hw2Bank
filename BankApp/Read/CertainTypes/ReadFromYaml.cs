using BankApp.Models;
using BankApp.Services;
using DomainModel.Factories;
using DomainModel.Read.CertainTypes;

namespace BankApp.ReadData
{
    public class ReadFromYaml : ReadFromFile
    {
        protected override string FileType => "yaml";
        protected override void ParseData(string content, IFactory factory)
        {
            string[] lines = content.Split("- ");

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
                    factory.FactoryMethod(currentArray.ToArray());
                    
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            
        }
    }
}