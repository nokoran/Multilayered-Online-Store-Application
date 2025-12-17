using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ConsoleEShop;
using ConsoleEShop.Models;

namespace Application.Menus
{
    /// <summary>
    /// 
    /// </summary>
    public class GuestMenu : IMenu
    {
        private readonly IRepository _repo;
        private readonly IConsole _console;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repo"></param>
        /// <param name="console"></param>
        public GuestMenu(IRepository repo, IConsole console)
        {
            _repo = repo;
            _console = console;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 
        /// </summary>
        public delegate void LogInHendler(User user);
        /// <summary>
        /// 
        /// </summary>
        public event LogInHendler? NotifyOfLogginIn;
        /// <summary>
        /// Shows the product list.
        /// </summary>
        /// <returns></returns>
        public string SeeProducts()
        {
            var products = _repo.GetAllProducts();

            return GetStringOfEnumerable(products);
        }
        /// <summary>
        /// Turns Enumerable of type T into a string.
        /// </summary>
        /// <param name="enumer"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private string GetStringOfEnumerable<T>(IEnumerable<T> enumer)
        {
            StringBuilder bld = new StringBuilder();

            foreach (T item in enumer)
            {
                bld.Append(item + "\n");
            }

            return bld.ToString();
        }
        /// <summary>
        /// Returns products with corresponding name.
        /// </summary>
        /// <returns></returns>
        public string FindProdByName()
        {
            _console.WriteLine("Input name of the product:");

            string name = _console.ReadLine().Trim();

            Product prod = _repo.GetProductByName(name);

            if (prod != null)
            {
                return prod.ToString();
            }
            else
            {
                return "There is no such product in the store.";
            }
        }
        /// <summary>
        /// Starts procedure of Logging In.
        /// </summary>
        /// <returns></returns>
        public string LogIn()
        {
            _console.WriteLine("Email:");
            string email = _console.ReadLine();
            _console.WriteLine("Password:");
            string password = _console.ReadLine();

            User user = _repo.GetAllUsers().FirstOrDefault(u => (u.email == email) && (u.password == password))!;

            if (user != null)
            {
                NotifyOfLogginIn?.Invoke(user);
                return "WellCome back!";
            }
            else
            {
                return "Wrong email or password";
            }
        }
        /// <summary>
        /// Starts procedure of Registering.
        /// </summary>
        /// <returns></returns>
        public string Register()
        {
            _console.WriteLine("Email:");
            string email = _console.ReadLine();

            if (!email.Contains("@"))
            {
                return "Email should contain '@' symbol."; 
            }
            var registeredEmails = _repo.GetAllUsers().Select(u => u.email);
            if (registeredEmails.Contains(email))
            {
                return "Email already registered."; 
            } 

            _console.WriteLine("Password:");
            string password = _console.ReadLine();

            _console.WriteLine("Confirm password:");
            string confPass = _console.ReadLine();

            if (password != confPass)
            {
                return "Passwords don't match!"; 
            }

            User newUser = _repo.AddUser(email, password, false);
            NotifyOfLogginIn?.Invoke(newUser);
            return "Registered";
        }
        /// <summary>
        /// Exits the current window.
        /// </summary>
        /// <returns></returns>
        public string Exit()
        {
            IsActive = false;
            return "Closing...";
        }
        
        /// <summary>
        /// Main user interaction mechanism.
        /// </summary>
        /// <returns></returns>
        public string ChooseOptions()
        {
            PrintOptions();

            return ExecuteOption(GetOption());
        }

        /// <summary>
        /// Executes the logic corresponding to chosen option.
        /// </summary>
        /// <param name="opt"></param>
        /// <returns></returns>
        private string ExecuteOption(string opt)
        {
            Dictionary<string, Func<string>> dict = GetOptionDict();

            try
            {
                 return dict[opt]();
            }
            catch (KeyNotFoundException)
            {
                return "Incorrect input!";
            }   
        }

        private Dictionary<string, Func<string>> GetOptionDict()
        {
            var dict = new Dictionary<string, Func<string>>();

            dict.Add("1", SeeProducts);
            dict.Add("2", FindProdByName);
            dict.Add("3", LogIn);
            dict.Add("4", Register);
            dict.Add("5", Exit);

            return dict;
        }

        /// <summary>
        /// Reads the input of user.
        /// </summary>
        /// <returns></returns>
        private string GetOption()
        {
            return _console.ReadLine().Trim();
        }
        
        /// <summary>
        /// Shows options to choose from.
        /// </summary>
        private void PrintOptions()
        {
            _console.WriteLine("1) See products");
            _console.WriteLine("2) Find product by name");
            _console.WriteLine("3) Log In");
            _console.WriteLine("4) Register");
            _console.WriteLine("5) Exit");
        }
    }
}