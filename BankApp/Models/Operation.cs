using BankApp.WriteData.Interfaces;

namespace BankApp.Models
{
    public class Operation : IIdentifiable
    {
        private string _description = "";

        public Operation(int id, Type type, BankAccount bankAccountId, double amount, DateTime date,
            Category categoryId, string description = "")
        {
            Id = id;
            Type = type;
            BankAccountId = bankAccountId;
            Amount = amount;
            Date = date;
            Description = string.IsNullOrWhiteSpace(description) ? "" : description.Trim();
            CategoryId = categoryId;
        }

        public Type Type { get; }
        public BankAccount BankAccountId { get; }
        public double Amount { get; }
        public DateTime Date { get; }

        public string Description
        {
            get => _description;
            set => _description = value.Length == 0 ? "" : value.Trim();
        }

        public Category CategoryId { get; }
        public int Id { get; }

        public void Accept(IWriter writer) { writer.Write(this); }

        public override string ToString()
        {
            return Description != ""
                ? $"Id: {Id},\n" +
                  $"Type: {Type},\n" +
                  $"BankAccountId: {BankAccountId},\n" +
                  $"Amount: {Amount:F2},\n" +
                  $"Date: {Date},\n" +
                  $"Description: {Description},\n" +
                  $"CategoryId: {CategoryId}\n"
                : $"Id: {Id},\n" +
                  $"Type: {Type},\n" +
                  $"BankAccountId: {BankAccountId},\n" +
                  $"Amount: {Amount:F2},\n" +
                  $"Date: {Date},\n" +
                  $"CategoryId: {CategoryId}\n";
        }
    }
}