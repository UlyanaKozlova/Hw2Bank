using BankApp.Activities.MenuItems;
using BankApp.Activities.MenuItems.Statistics;

namespace BankApp.Activities
{
    /// <summary>
    ///     Класс, отвечающий за запуск меню с определенными командами.
    /// </summary>
    public static class MenuExecutor
    {
        public static void Start(List<IMenuItem> menuItems, bool isWithTimer = false, bool isSubMenu = true)
        {
            List<IMenuItem> finalMenuItems = new();
            finalMenuItems.AddRange(menuItems);
            if (isWithTimer)
            {
                finalMenuItems.AddRange(menuItems.Select(menuItem => new CountTime(menuItem)));
            }

            finalMenuItems.Add(isSubMenu ? new ExitSubMenu() : new ExitMenu());
            new Menu(finalMenuItems).Show();
        }
    }
}