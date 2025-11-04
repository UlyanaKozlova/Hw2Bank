using BankApp.Models;
using BankApp.Storages;
using DomainModel.WriteData;

namespace DomainModel.Models
{
    public class BankAccount : IIdentifiable
    {
        public string Name { get; }
        public double Balance { get; }
        public int Id { get; }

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
                Name = input[1];
                Balance = balance;
            }
            else
            {
                throw new ArgumentException("Неправильный формат ввода - ошибка парсинга!");
            }
        }

        public void Accept(IWriter writer)
        {
            writer.Write(this);
        }

        public override string ToString()
        {
            return $"Id: {Id}, Title: {Name}, Balance: {Balance}";
        }
    }
}