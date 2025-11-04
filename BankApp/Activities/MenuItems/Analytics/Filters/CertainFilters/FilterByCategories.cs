using BankApp.Models;
using BankApp.Services;
using BankApp.Services.Interfaces;

namespace BankApp.Activities.MenuItems.Analytics.Filters.CertainFilters
{
    public class FilterByCategories(ICategoryService categoryService) : IFilter
    {
        public string Name => "По категориям";
        private string SelectedCategory { get; set; } = "";

        public List<Operation> Filter(List<Operation> operations)
        {
            return string.IsNullOrEmpty(SelectedCategory)
                ? operations
                : operations.Where(operation => operation.CategoryId.Name == SelectedCategory).ToList();
        }

        public void GetFilterChoice()
        {
            List<string> allCategories = categoryService.GetAll()
                .Select(c => c.Name)
                .Distinct()
                .ToList();

            Console.WriteLine("\nДоступные категории:");
            for (int i = 0; i < allCategories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {allCategories[i]}");
            }

            Console.Write("Введите номер категории или Enter для выбора всех категорий: ");
            string categoryInput = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(categoryInput))
            {
                Console.WriteLine("Выбраны все категории.");
                SelectedCategory = "";
            }
            else if (int.TryParse(categoryInput, out int categoryNumber) &&
                     categoryNumber >= 1 && categoryNumber <= allCategories.Count)
            {
                SelectedCategory = allCategories[categoryNumber - 1];
                Console.WriteLine($"Выбрана категория: {SelectedCategory}");
            }
            else
            {
                Console.WriteLine("Некорректный ввод. Будут использованы все категории.");
                SelectedCategory = "";
            }
        }

        public void Reset()
        {
            SelectedCategory = "";
        }
    }
}