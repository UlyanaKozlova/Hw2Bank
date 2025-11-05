using BankApp.Factories;
using System.Globalization;
using System.Text.Json;

namespace BankApp.Read.CertainTypes
{
    public class ReadFromJson : ReadFromFile
    {
        protected override string FileType => "json";

        protected override void ParseData(string content, IFactory factory)
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(content);

                foreach (JsonElement item in doc.RootElement.EnumerateArray())
                {
                    try
                    {
                        string[] parameters = item.EnumerateObject()
                            .Select(prop => ConvertValueToString(prop.Value))
                            .ToArray();

                        factory.FactoryMethod(parameters);
                    }
                    catch (ArgumentException e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
            }
            catch (JsonException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine(e.Message);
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