using BankApp.Models;
using DomainModel.Factories;
using DomainModel.Read.CertainTypes;
using System.Globalization;
using System.Text.Json;

namespace BankApp.ReadData
{
    public class ReadFromJson : ReadFromFile
    {
        protected override string FileType => "json";

        protected override List<IIdentifiable> ParseData(string content, Factory creator)
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(content);
                List<IIdentifiable> result = [];

                foreach (JsonElement item in doc.RootElement.EnumerateArray())
                {
                    try
                    {
                        string[] parameters = item.EnumerateObject()
                            .Select(prop => ConvertValueToString(prop.Value))
                            .ToArray();

                        IIdentifiable obj = creator.FactoryMethod(parameters);
                        result.Add(obj);
                    }
                    catch (ArgumentException e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }

                return result;
            }
            catch (JsonException e)
            {
                Console.WriteLine(e.Message);
                return [];
            }
        }

        private string ConvertValueToString(JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.String => element.GetString() ?? "",
                JsonValueKind.Number when element.TryGetInt32(out int intValue) => intValue.ToString(),
                JsonValueKind.Number when element.TryGetDouble(out double doubleValue) => doubleValue.ToString(
                    CultureInfo.InvariantCulture),
                _ => ""
            };
        }
    }
}