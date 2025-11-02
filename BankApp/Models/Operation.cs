using BankApp.Models;
using BankApp.Storages;
using DomainModel.WriteData;

namespace DomainModel.Models
{
    public class Operation : IIdentifiable
    {
        public Type Type { get; }
        public BankAccount BankAccountId { get; }
        public double Amount { get; }
        public DateTime Date { get; }
        public string Description { get; } = "";
        public Category CategoryId { get; }
        public int Id { get; }
        public Operation(string[] input)
        {
            if (!(input.Length == 6 || input.Length == 7))
            {
                throw new ArgumentException("Operation needs 6 or 7 arguments!");
            }

            if (int.TryParse(input[0], out int id)
                && Enum.TryParse(input[1], out Type type)
                && int.TryParse(input[2], out int bankAccountId)
                && double.TryParse(input[3], out double amount)
                && DateTime.TryParse(input[4], out DateTime date)
                && int.TryParse(input[^1], out int categoryId))
            {
                if (!BankAccountsStorage.IdExists(bankAccountId))
                {
                    throw new ArgumentException("Account does not exist!");
                }

                if (!CategoriesStorage.IdExists(categoryId))
                {
                    throw new ArgumentException("Category does not exist!");
                }

                if (input.Length == 7)
                {
                    Description = input[5];
                }

                Id = id;
                Type = type;
                BankAccountId = BankAccountsStorage.Get(bankAccountId);
                Amount = amount;
                Date = date;
                CategoryId = CategoriesStorage.Get(categoryId);
            }


            else
            {
                throw new ArgumentException("Incorrect input format - parsing error!");
            }
        }
        public void Accept(IWriter writer)
        {
            writer.Write(this);
        }
        
        public override string ToString()
        {
            return Description != ""
                ? $"Id: {Id},\n" +
                  $"Type: {Type},\n" +
                  $"BankAccountId: {BankAccountId},\n" +
                  $"Amount: {Amount},\n" +
                  $"Date: {Date},\n" +
                  $"Description: {Description},\n" +
                  $"CategoryId: {CategoryId}\n"
                : $"Id: {Id},\n" +
                  $"Type: {Type},\n" +
                  $"BankAccountId: {BankAccountId},\n" +
                  $"Amount: {Amount},\n" +
                  $"Date: {Date},\n" +
                  $"CategoryId: {CategoryId}\n";
        }
    }
}