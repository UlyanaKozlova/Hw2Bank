using BankApp.Factories.Interfaces;
using BankApp.Models;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Factories
{
    public class BankAccountFactory(IBankAccountService bankAccountService) : IBankAccountFactory
    {
        public List<string> Fields => ["Title", "Balance"];
        public string Name()
        {
            return "BankAccounts";
        }

        public void FactoryMethod(string[] input)
        {
            if (input.Length != 3)
            {
                throw new ArgumentException("У банковского аккаунта должно быть 3 аргумента!");
            }

            string name = input[1].Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Название банковского аккаунта не может быть пустым!");
            }

            if (!double.TryParse(input[2], out double balance))
            {
                throw new ArgumentException("Неверный формат баланса!");
            }

            int id = bankAccountService.LastId();

            BankAccount account = new(id, name, balance);
            bankAccountService.UpdateStorage(account);
        }

        
    }
}