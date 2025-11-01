using BankApp.Models;
using DomainModel.WriteData;

namespace DomainModel.Models
{
    public class Category : IIdentifiable
    {
        public Category(string[] input)
        {
            if (input.Length != 3)
            {
                throw new ArgumentException("У категории 3 поля!");
            }

            if (int.TryParse(input[0], out int id) && Enum.TryParse(input[1], true, out Type parsedType))
            {
                Id = id;
                Type = parsedType;
                Name = input[2];
            }
            else
            {
                throw new ArgumentException("Неправильный формат категории!");
            }
        }

        public Type Type { get; }
        public string Name { get; }
        public int Id { get; }

        public void Accept(IWriter writer)
        {
            writer.Write(this);
        }

        public override string ToString()
        {
            return $"Id: {Id}, Type: {Type}, Title: {Name}";
        }
    }
}