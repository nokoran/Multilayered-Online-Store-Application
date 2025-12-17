using ConsoleEShop.Consoles;
using ConsoleEShop.Models;
using System;
using Application.Menus;

namespace ConsoleEShop
{
    class ConsoleShop
    {
        public IMenu menu = new GuestMenu(new SpyRepository(), new ConsoleWrapper());

        /// <summary>
        /// Starts new ConsoleShop session.
        /// </summary>
        public void Start()
        {
            (menu as GuestMenu).NotifyOfLogginIn += LogIn;
            while (menu.IsActive)
            {
                Console.Clear();

                Console.WriteLine(menu.ChooseOptions());
                Console.WriteLine("Press any key...");
                Console.ReadKey();
            }
        }
        /// <summary>
        /// Log In logic
        /// </summary>
        /// <param name="user"></param>
        public void LogIn(User user)
        {
            if (user.IsAdmin)
            {
                menu = new AdminMenu(new SpyRepository(), new ConsoleWrapper(), user);
                (menu as AdminMenu).NotifyOfLoggingOut += LogOut;
            }
            else
            {
                menu = new UserMenu(new SpyRepository(), new ConsoleWrapper(), user);
                (menu as UserMenu).NotifyOfLoggingOut += LogOut;
            }
        }
        /// <summary>
        /// Log Out logic
        /// </summary>
        public void LogOut()
        {
            menu = new GuestMenu(new SpyRepository(), new ConsoleWrapper());
            (menu as GuestMenu).NotifyOfLogginIn += LogIn;
        }

    }
}
