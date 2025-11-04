using Activities;
using BankApp.Activities.MenuItems;

namespace BankApp.Activities
{
    public class MenuExecutor
    {
        public static void Start(List<IMenuItem> menuItems, bool isWithTimer=false, bool isSubMenu = true)
        {
            List<IMenuItem> newItems =menuItems;
            if (isWithTimer)
            {
                foreach (IMenuItem menuItem in menuItems.ToList())
                {
                    menuItems.Add(new CountTime(menuItem));
                }
            }

            if (isSubMenu)
            {
                menuItems.Add(new ExitSubMenu());
            }
            else
            {
                menuItems.Add(new ExitMenu());
            }
            
            
            Menu mainMenu = new (newItems);
            mainMenu.Show();
        }
    }
}

// todo проверка на отриц сумму операции