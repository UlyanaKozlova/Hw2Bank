using BankApp.Activities.MenuItems.Filters.Interfaces;
using DomainModel.Models;
using Type = DomainModel.Models.Type;

namespace BankApp.Activities.MenuItems.Filters.CertainFilters
{
    public class FilterByType:IFilter
    {
        private Type? SelectedType { get; set; }

        public string Name  => "По типу операций";

        public List<Operation> Filter(List<Operation> operations)
        {
            return !SelectedType.HasValue ? operations : operations.Where(operation => operation.Type == SelectedType.Value).ToList();
        }

        public void RequestFilterParameters()
        {
            Console.WriteLine("\nВыберите тип операции:");
            Console.WriteLine("1. Доходы");
            Console.WriteLine("2. Расходы");
            Console.WriteLine("3. Все операции");
            Console.Write("Введите номер: ");

            string input = Console.ReadLine() ?? "";
            SelectedType = input switch
            {
                "1" => Type.Income,
                "2" => Type.Expense,
                _ => null
            };
            Console.WriteLine($"Выбран тип: {SelectedType?.ToString() ?? "Все операции"}");
        }
    
        public void Reset()
        {
            SelectedType = null; 
        }
    }
}