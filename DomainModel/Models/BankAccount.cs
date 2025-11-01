using BankApp.Models;
using DomainModel.WriteData;

namespace DomainModel.Models
{
    public class BankAccount : IIdentifiable
    {
        public BankAccount(string[] input)
        {
            if (input.Length != 3)
            {
                throw new ArgumentException("Bank account needs 3 arguments!");
            }

            if (int.TryParse(input[0], out int id) && double.TryParse(input[2], out double balance))
            {
                Id = id;
                Name = input[1];
                Balance = balance;
            }
            else
            {
                throw new ArgumentException("Incorrect input format - parsing error!");
            }
        }

        public string Name { get; }
        public double Balance { get; }
        public int Id { get; }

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