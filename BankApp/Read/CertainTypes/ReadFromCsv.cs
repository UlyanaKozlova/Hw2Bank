using BankApp.Factories.Interfaces;

namespace BankApp.Read.CertainTypes
{
    public class ReadFromCsv : ReadFromFile
    {

        protected override string FileType => "csv";

        protected override void ParseData(string content, IFactory creator)
        {
            string[] lines = content.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                try
                {
                   creator.FactoryMethod(lines[i].Split(','));
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
    }
}