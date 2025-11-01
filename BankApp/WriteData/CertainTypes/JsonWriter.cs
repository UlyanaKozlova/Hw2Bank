using Activities.MenuItems.Analytics;
using BankApp.Models;
using DomainModel.Models;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace DomainModel.WriteData
{
    public class JsonWriter : FileWriter, IWriter
    {
        private readonly List<object> _data = new();

        public override string Type => "json";

        public override void Write(Category category)
        {
            _data.Add(new { id = category.Id, type = category.Type, name = category.Name });
        }

        public override void Write(Operation operation)
        {
            _data.Add(new
            {
                id = operation.Id,
                type = operation.Type,
                bank_account_id = operation.BankAccountId.Id,
                amount = operation.Amount,
                date = operation.Date,
                description = operation.Description,
                category_id = operation.CategoryId.Id
            });
        }

        public override void Write(BankAccount bankAccount)
        {
            _data.Add(new { id = bankAccount.Id, name = bankAccount.Name, balance = bankAccount.Balance });
        }

        public override void Write(CountProfit countProfit)
        {
            throw new NotImplementedException();
        }

        public override void Execute(List<IIdentifiable> storage)
        {
            foreach (IIdentifiable item in storage)
            {
                item.Accept(this);
            }

            JsonSerializerOptions options = new()
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            StringBuilder.Append(JsonSerializer.Serialize(_data, options));
            SaveToFile(GetFileName());
        }
    }
}