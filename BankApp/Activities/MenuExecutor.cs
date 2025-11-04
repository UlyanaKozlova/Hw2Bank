using Activities;
using BankApp.Activities.MenuItems;

namespace BankApp.Activities
{
    public class MenuExecutor
    {
        public static void Start(List<IMenuItem> menuItems, bool isWithTimer = false, bool isSubMenu = true)
        {
            List<IMenuItem> finalMenuItems = new ();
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