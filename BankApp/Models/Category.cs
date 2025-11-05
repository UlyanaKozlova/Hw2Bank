using BankApp.WriteData.Interfaces;

namespace BankApp.Models
{
    public class Category : IIdentifiable
    {
        private string _name = null!;

        public Category(int id, Type type, string name)
        {
            Id = id;
            Type = type;
            Name = name;
        }

        public Type Type { get; }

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

        public int Id { get; }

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