using BankApp.WriteData.Interfaces;
using Type = BankApp.Models.Type;

namespace BankApp.Models
{
    public class Category : IIdentifiable
    {
        public int Id { get; }
        public Type Type { get; }
        private string _name = null!;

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

        public Category(int id, Type type, string name)
        {
            Id = id;
            Type = type;
            Name = name;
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