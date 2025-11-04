using BankApp.Models;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.Analytics.Filters.CertainFilters
{
    public class FilterByBankAccounts(IBankAccountService bankAccountService) : IFilter
    {
        public string Name => "По банковским счетам";
        private string SelectedAccount { get; set; } = "";

        public List<Operation> Filter(List<Operation> operations)
        {
            return string.IsNullOrEmpty(SelectedAccount)
                ? operations
                : operations.Where(operation => operation.BankAccountId.Name == SelectedAccount).ToList();
        }

        public void GetFilterChoice()
        {
            List<string> allBankAccounts = bankAccountService.GetAll()
                .Select(account => account.Name)
                .Distinct()
                .ToList();

            Console.WriteLine("\nДоступные банковские счета:");
            for (int i = 0; i < allBankAccounts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {allBankAccounts[i]}");
            }

            Console.Write("Введите номер счета или Enter для выбора всех счетов: ");
            string accountInput = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(accountInput))
            {
                Console.WriteLine("Выбраны все банковские счета.");
                SelectedAccount = "";
            }
            else if (int.TryParse(accountInput, out int accountNumber) &&
                     accountNumber >= 1 && accountNumber <= allBankAccounts.Count)
            {
                SelectedAccount = allBankAccounts[accountNumber - 1];
                Console.WriteLine($"Выбран счет: {SelectedAccount}");
            }
            else
            {
                Console.WriteLine("Некорректный ввод. Будут использованы все счета.");
                SelectedAccount = "";
            }
        }

        public void Reset()
        {
            SelectedAccount = "";
        }
    }
}