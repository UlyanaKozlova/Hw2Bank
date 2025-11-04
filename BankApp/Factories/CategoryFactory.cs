using BankApp.Factories.Interfaces;
using BankApp.Models;
using BankApp.Services;
using BankApp.Services.Interfaces;
using Type = BankApp.Models.Type;

namespace BankApp.Factories
{
    public class CategoryFactory(ICategoryService categoryService) : ICategoryFactory
    {
        public List<string> Fields => ["Type (Income/Expense)", "Title"];

        public string Name()
        {
            return "Categories";
        }

        public void FactoryMethod(string[] input)
        {
            if (input.Length != 3)
            {
                throw new ArgumentException("У категории должно быть 3 аргумента!");
            }

            if (!Enum.TryParse(input[1], true, out Type type))
            {
                throw new ArgumentException("Неверный формат типа категории (Income/Expense)!");
            }

            string name = input[2].Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Название категории не может быть пустым!");
            }

            int id = categoryService.LastId();

            Category category = new(id, type, name);
            categoryService.UpdateStorage(category);
        }
    }
}