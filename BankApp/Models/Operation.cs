using BankApp.Models;
using BankApp.Storages;
using DomainModel.WriteData;

namespace DomainModel.Models
{
    public class Operation : IIdentifiable
    {
        public int Id { get; }
        public Type Type { get; }
        public BankAccount BankAccountId { get; }
        public double Amount { get; }
        public DateTime Date { get; }
        private string _description = "";
        public string Description
        {
            get => _description;
            set => _description = value.Length==0 ? "" : value.Trim();
        }
        public Category CategoryId { get; }
        public Operation(string[] input)
        {
            if (!(input.Length == 6 || input.Length == 7))
            {
                throw new ArgumentException("У операции должно быть 6 или 7 аргументов!");
            }

            if (Enum.TryParse(input[1], out Type type)
                && int.TryParse(input[2], out int bankAccountId)
                && double.TryParse(input[3], out double amount)
                && DateTime.TryParse(input[4], out DateTime date)
                && int.TryParse(input[^1], out int categoryId))
            {
                if (!BankAccountsStorage.IdExists(bankAccountId))
                {
                    throw new ArgumentException("Банковский аккаунт с таким id не существует!");
                }

                if (!CategoriesStorage.IdExists(categoryId))
                {
                    throw new ArgumentException("Категория с таким id не существует!");
                }

                if (input.Length == 7)
                {
                    Description = input[5];
                }

                Id = OperationsStorage.LastId();
                OperationsStorage.Ids.Add(Id);
                Type = type;
                BankAccountId = BankAccountsStorage.Get(bankAccountId);
                Amount = amount;
                Date = date;
                CategoryId = CategoriesStorage.Get(categoryId);
            }


            else
            {
                throw new ArgumentException("Неправильный формат ввода- ошибка парсинга!");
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