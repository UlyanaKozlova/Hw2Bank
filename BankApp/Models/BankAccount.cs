using BankApp.WriteData.Interfaces;

namespace BankApp.Models
{
    public class BankAccount : IIdentifiable
    {
        private string _name = null!;

        public BankAccount(int id, string name, double balance)
        {
            Id = id;
            Name = name;
            Balance = balance;
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Название банковского аккаунта не может быть пустым");
                }

                _name = value.Trim();
            }
        }

        public double Balance { get; private set; }
        public int Id { get; }

        public void Accept(IWriter writer)
        {
            writer.Write(this);
        }

        /// <summary>
        ///     Метод для пересчета баланса банковского аккаунта при добавлении новой операции.
        /// </summary>
        public void UpdateBalance(double amount, Type operationType)
        {
            switch (operationType)
            {
                case Type.Income:
                    Balance += amount;
                    break;
                case Type.Expense:
                    Balance -= amount;
                    break;
            }
        }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Balance: {Balance:F2}";
        }
    }
}