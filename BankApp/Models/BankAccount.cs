using BankApp.Models;
using BankApp.Storages;
using DomainModel.WriteData;

namespace DomainModel.Models
{
    public class BankAccount : IIdentifiable
    {
        public int Id { get; }
        private string _name;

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

        public BankAccount(string[] input)
        {
            if (input.Length != 3)
            {
                throw new ArgumentException("У банковского аккаунта 3 аргумента!");
            }

            if (double.TryParse(input[2], out double balance))
            {
                Id = BankAccountsStorage.LastId();
                BankAccountsStorage.Ids.Add(Id);
                _name = input[1].Trim() ?? throw new ArgumentException("Название банковского аккаунта не может быть пустым");
                Name = input[1]; 
                Balance = balance;
            }
            else
            {
                throw new ArgumentException("Неправильный формат ввода - ошибка парсинга!");
            }
        }
        public void UpdateBalance(double amount, Type operationType)
        {
            if (operationType == Type.Income)
            {
                Balance += amount;
            }
            else if (operationType == Type.Expense)
            {
                Balance -= amount;
            }
        }
        public void Accept(IWriter writer)
        {
            writer.Write(this);
        }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Balance: {Balance}";
        }
    }
}