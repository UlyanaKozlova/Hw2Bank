using BankApp.Models;
using BankApp.Services.CategoriesService;

namespace BankApp.Activities.MenuItems.Analytics.Filters.CertainFilters
{
    public class FilterByCategories(ICategoryService categoryService) : IFilter
    {
        private string SelectedCategory { get; set; } = "";
        public string Name => "По категориям";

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

            Console.Write("Введите номер категории или что угодно для выбора всех категорий: ");
            string categoryInput = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(categoryInput))
            {
                Console.WriteLine("Выбраны все категории.");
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
            }
        }

        public void Reset()
        {
            SelectedCategory = "";
        }
    }
}