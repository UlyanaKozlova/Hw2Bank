using BankApp.Models;
using BankApp.Storages;
using DomainModel.WriteData;

namespace DomainModel.Models
{
    public class Category : IIdentifiable
    {
        public int Id { get; }
        public Type Type { get; }
        private string _name;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Название категории не может быть пустым");
                }

                _name = value.Trim();
            }
        }

        public Category(string[] input)
        {
            if (input.Length != 3)
            {
                throw new ArgumentException("У категории 3 поля!");
            }

            if (Enum.TryParse(input[1], true, out Type parsedType))
            {
                Id = CategoriesStorage.LastId();
                CategoriesStorage.Ids.Add(Id);
                Type = parsedType;
                _name = input[2].Trim() ?? throw new ArgumentException("Название категории не может быть пустым!");
                Name = _name;
            }
            else
            {
                throw new ArgumentException("Неправильный формат категории!");
            }
        }

        public void Accept(IWriter writer)
        {
            writer.Write(this);
        }

        public override string ToString()
        {
            return $"Id: {Id}, Type: {Type}, Name: {Name}";
        }
    }
}