using BankApp.Models;
using BankApp.Services.BankAccountsService;
using BankApp.Services.CategoriesService;
using BankApp.Services.OperationsService;
using Type = BankApp.Models.Type;

namespace BankApp.Factories.OperationsFactory
{
    public class OperationFactory(
        IBankAccountService bankAccountService,
        ICategoryService categoryService,
        IOperationService operationService)
        : IOperationFactory
    {
        public List<string> Fields =>
        [
            "Type (Income/Expense)", "BankAccountId", "Amount", "Date (YYYY-MM-DD)", "Description (can be empty)",
            "CategoryId"
        ];

        public void FactoryMethod(string[] input)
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
                if (!bankAccountService.Exists(bankAccountId))
                {
                    throw new ArgumentException("Банковский аккаунт с таким id не существует!");
                }

                if (!categoryService.Exists(categoryId))
                {
                    throw new ArgumentException("Категория с таким id не существует!");
                }

                if (amount < 0)
                {
                    throw new ArgumentException("Сумма должна быть больше 0!");
                }

                string description = input.Length == 7 ? input[5] : "";
                int id = operationService.LastId();

                operationService.UpdateStorage(new Operation(id,
                    type,
                    bankAccountService.Get(bankAccountId),
                    amount,
                    date,
                    categoryService.Get(categoryId),
                    description));
            }
            else
            {
                throw new ArgumentException("Неправильный формат ввода — ошибка парсинга!");
            }
        }

        public string Name()
        {
            return "Operations";
        }
    }
}