using BankApp.Activities.MenuItems;

namespace BankApp.Activities
{
    /// <summary>
    ///     Класс для обработки меню и выбора пользователя.
    /// </summary>
    public class Menu(List<IMenuItem> menuItems)
    {
        public void Show()
        {
            int choice;
            do
            {
                Console.Clear();
                Render();
                bool digitOk = false;
                do
                {
                    Console.Write("Введите цифру: ");
                    if (int.TryParse(Console.ReadLine(), out choice) && choice >= 1 && choice <= menuItems.Count)
                    {
                        digitOk = true;
                    }
                } while (!digitOk);

                try
                {
                    menuItems[choice - 1].Execute();
                    Console.WriteLine("Нажмите любую кнопку для продолжения.");
                    Console.ReadKey(true);
                }
                catch (MenuExitException)
                {
                    return;
                }
            } while (choice != menuItems.Count);
        }

        private void Render()
        {
            for (int i = 0; i < menuItems.Count; i++)
            {
                Console.WriteLine($"{i + 1} {menuItems[i].Title}");
            }
        }
    }
}