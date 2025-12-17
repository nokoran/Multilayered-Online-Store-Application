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
    public class UserMenu : IMenu
    {
        /// <summary>
        /// 
        /// </summary>
        public User User { get; }
        private protected readonly IRepository Repo;
        private protected readonly IConsole Console;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repo"></param>
        /// <param name="console"></param>
        /// <param name="user"></param>
        public UserMenu(IRepository repo, IConsole console, User user)
        {
            Repo = repo;
            Console = console;
            User = user;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 
        /// </summary>
        public delegate void LogOutHendler();
        /// <summary>
        /// 
        /// </summary>
        public event LogOutHendler? NotifyOfLoggingOut;


        private protected List<OrderItem> Cart { get; set; } = new List<OrderItem>();

        /// <summary>
        /// Shows the product list.
        /// </summary>
        /// <returns></returns>
        public string SeeProducts()
        {
            var products = Repo.GetAllProducts();

            return GetStringOfEnumerable(products);
        }
        /// <summary>
        /// Turns Enumerable of type T into a string.
        /// </summary>
        /// <param name="enumer"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private protected string GetStringOfEnumerable<T>(IEnumerable<T> enumer)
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
            Console.WriteLine("Input name of the product:");

            string name = Console.ReadLine().Trim();

            Product prod = Repo.GetProductByName(name);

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
        /// Adds chosen product to cart.
        /// </summary>
        /// <returns></returns>
        public string AddToCart()
        {
            Console.WriteLine("Input the name of the product:");
            string name = Console.ReadLine();

            Product prod = Repo.GetProductByName(name);

            if (prod is null)
            {
                return "There is no such product in the store.";
            }

            if (PresentInCart(prod.Name))
            {
                OrderItem productInCart = Cart.FirstOrDefault(item => item.product.Name == prod.Name)!;
                productInCart.Quantity++;
                return "Quantity Increased by 1";
            }
            else
            {
                var newItem = new OrderItem(prod);
                Cart.Add(newItem);
                return "New Item Added";
            }
        }
        /// <summary>
        /// Checks if product is already present in cart.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private protected bool PresentInCart(string name)
        {
            return Cart.Any(item => item.product.Name == name);
        }
        /// <summary>
        /// Shows the cart.
        /// </summary>
        /// <returns></returns>
        public string ShowCart()
        {
            if (Cart.Count == 0)
                System.Console.WriteLine("Cart is empty.");
            return GetStringOfEnumerable(Cart);
        }
        /// <summary>
        /// Confirms order.
        /// </summary>
        /// <returns></returns>
        public string ConfirmOrder()
        {
            if (Cart.Count == 0)
            {
                return "Your cart is empty.";
            }

            Order order = new Order()
            {
                Items = Cart,
                UserId = User.Id
            };

            if (order.TotalPrice > User.balance)
            {
                return "There is not enough money on your balance";
            }

            Repo.AddOrder(order);
            User.balance -= order.TotalPrice;
            Cart = new List<OrderItem>();
            return "You successfuly created an order. Money withdrawn." + "\n" + 
                "Please let us know as soon as you receive it.";
        }
        /// <summary>
        /// Makes the cart empty.
        /// </summary>
        /// <returns></returns>
        public string EmptyCart()
        {
            Cart = new List<OrderItem>();
            return "Your cart is empty.";
        }
        /// <summary>
        /// Shows current user's order history.
        /// </summary>
        /// <returns></returns>
        public string SeeOrderHistory()
        {
            List<Order> userOrders = Repo.GetOrdersByUserId(User.Id);

            return GetStringOfEnumerable(userOrders);
        }
        /// <summary>
        /// Sets chosen order's status to "Received"
        /// </summary>
        /// <returns></returns>
        public string SetStatusReceived()
        {
            Console.WriteLine("Input ID of order you received:");
            try
            {
                int id = Convert.ToInt32(Console.ReadLine());
                if (!Repo.GetOrdersByUserId(User.Id).Select(o => o.Id).Contains(id))
                {
                    return "There is no order in your history with such ID.";
                }
                Repo.GetOrderById(id).status = OrderStatus.Received;
                return $"Status 'Received' set to order with ID {id}";
            }
            catch (OverflowException)
            {
                return "outside the range of the Int32 type.";
            }
            catch (FormatException)
            {
                return "Not valid Id!";
            }
        }
        /// <summary>
        /// Cancels the order.
        /// </summary>
        /// <returns></returns>
        public string CancelOrder()
        {
            Console.WriteLine("Input ID of order you want to cancel:");
            try
            {
                int id = Convert.ToInt32(Console.ReadLine());
                if (!Repo.GetOrdersByUserId(User.Id).Select(o => o.Id).Contains(id))
                {
                    return "There is no order in your history with such ID.";
                }
                var order = Repo.GetOrderById(id);

                if(order.status == OrderStatus.Received ||
                    order.status == OrderStatus.Complete ||
                    order.status == OrderStatus.CanceledByUser ||
                    order.status == OrderStatus.CanceledByAdmin)
                {
                    return "You can't cancel this order";
                }

                order.status = OrderStatus.CanceledByUser;
                User.balance += order.TotalPrice;
                return $"Order with ID {id} cancelled. Money returned";
            }
            catch (OverflowException)
            {
                return "outside the range of the Int32 type.";
            }
            catch (FormatException)
            {
                return "Not valid Id!";
            }
        }
        /// <summary>
        /// Changes current user's password.
        /// </summary>
        /// <returns></returns>
        public string ChangePassword()
        {
            Console.WriteLine("Input your old password:");
            string pass = Console.ReadLine();

            if (pass != User.password)
            {
                return "Wrong password";
            }

            Console.WriteLine("Input your new password:");
            string newPass = Console.ReadLine();

            User.password = newPass;
            return "Password changed.";
        }
        /// <summary>
        /// Shows current user's balance.
        /// </summary>
        /// <returns></returns>
        public string CheckBalance()
        {
            return $"Your balance is {User.balance}";
        }
        /// <summary>
        /// Logs out of account
        /// </summary>
        /// <returns></returns>
        public string LogOut()
        {
            NotifyOfLoggingOut?.Invoke();
            return "Logging Out...";
        }
        /// <summary>
        /// Exits current window.
        /// </summary>
        /// <returns></returns>
        public string Exit()
        {
            IsActive = false;
            return "Closing...";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual Dictionary<string, Func<string>> GetOptionDict()
        {
            var dict = new Dictionary<string, Func<string>>();

            dict.Add("1", SeeProducts);
            dict.Add("2", FindProdByName);
            dict.Add("3", AddToCart);
            dict.Add("4", ShowCart);
            dict.Add("5", ConfirmOrder);
            dict.Add("6", EmptyCart);
            dict.Add("7", SeeOrderHistory);
            dict.Add("8", SetStatusReceived);
            dict.Add("9", CancelOrder);
            dict.Add("10", ChangePassword);
            dict.Add("11", CheckBalance);
            dict.Add("12", LogOut);
            dict.Add("13", Exit);

            return dict;
        }
        /// <summary>
        /// Shows options to choose from.
        /// </summary>
        protected virtual void PrintOptions()
        {
            Console.WriteLine("1) See products");
            Console.WriteLine("2) Find product by name");
            Console.WriteLine("3) Add product to cart");
            Console.WriteLine("4) Show cart");
            Console.WriteLine("5) Confirm order");
            Console.WriteLine("6) Empty cart");
            Console.WriteLine("7) See order history");
            Console.WriteLine("8) Set 'Received' status");
            Console.WriteLine("9) Cancel order");
            Console.WriteLine("10) Change password");
            Console.WriteLine("11) Check balance");
            Console.WriteLine("12) Log Out");
            Console.WriteLine("13) Exit");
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
        /// Reads the input of user.
        /// </summary>
        /// <returns></returns>
        private protected string GetOption()
        {
            return System.Console.ReadLine()!.Trim();
        }
        /// <summary>
        /// Executes the logic corresponding to chosen option.
        /// </summary>
        /// <param name="opt"></param>
        /// <returns></returns>
        private protected string ExecuteOption(string opt)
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
    }
}
