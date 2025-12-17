using System;
using System.Collections.Generic;
using System.Linq;
using ConsoleEShop;
using ConsoleEShop.Models;

namespace Application.Menus
{

    /// <summary>
    /// 
    /// </summary>
    public class AdminMenu : UserMenu
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="repo"></param>
        /// <param name="console"></param>
        /// <param name="user"></param>
        public AdminMenu(IRepository repo, IConsole console, User user) : base(repo, console, user)
        {
        }

        /// <summary>Returns the users information.</summary>
        /// <returns>
        ///   <br />
        /// </returns>
        public string SeeUsersInfo()
        {
            List<User> users = Repo.GetAllUsers();

            return GetStringOfEnumerable(users);
        }

        /// <summary>Changes the user password.</summary>
        /// <returns>
        ///   <br />
        /// </returns>
        public string ChangeUserPassword()
        {
            Console.WriteLine("Input the ID of user you want to modify:");

            int userId;
            try
            {
                userId = Convert.ToInt32(Console.ReadLine());
            }
            catch (OverflowException)
            {
                return "outside the range of the Int32 type.";
            }
            catch (FormatException)
            {
                return "Not valid Id!";
            }

            User user = Repo.GetUserById(userId);
            if (user is null)
            {
                return "No user with such ID";
            }

            Console.WriteLine("New password:");
            var newPassword = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(newPassword))
            {
                return "Invalid password!";
            }
            user.password = newPassword;

            Repo.UpdateUser(user);

            return "Password changed.";
        }

        /// <summary>Creates new product.</summary>
        /// <returns>
        ///   <br />
        /// </returns>
        public string AddProduct()
        {
            Console.WriteLine("Name:");
            string name = Console.ReadLine();

            Console.WriteLine("Price:");
            int price = Convert.ToInt32(Console.ReadLine());
            if (price <= 0)
            {
                return "Invalid price!";
            }

            bool success = Repo.AddProduct(new Product { Name = name, Price = price });
            if (success)
                return "Product added.";
            return "Name is invalid or already taken!";
        }


        /// <summary>Modifies the product.</summary>
        /// <returns>
        ///   <br />
        /// </returns>
        public string ModifyProduct()
        {
            Console.WriteLine("Input ID of the product:");
            int prodId = Convert.ToInt32(Console.ReadLine());

            Product prod = Repo.GetProductById(prodId);
 
            if (prod is null)
            {
                return "No product with such ID";
            }

            Product newProd = new Product();

            Console.WriteLine("New name:");
            newProd.Name = Console.ReadLine();

            Console.WriteLine("New price:");
            newProd.Price = Convert.ToInt32(Console.ReadLine());
            if (newProd.Price <= 0)
            {
                return "Invalid price!";
            }

            bool success = Repo.UpdateProduct(prodId, newProd);
            if (success)
            {
                return "Product changed.";
            }
            return "Invalid product data";
        }

        /// <summary>Returns the orders of user.</summary>
        /// <returns>
        ///   <br />
        /// </returns>
        public string SeeOrdersOfUser()
        {
            Console.WriteLine("Input ID of the user:");
            int userId = Convert.ToInt32(Console.ReadLine());

            if (!UserExists(userId))
            {
                return "No user with such Id!";
            }

            List<Order> orders = Repo.GetOrdersByUserId(userId);

            if (orders.Count == 0)
            {
                return "User hasn't made any purchase yet.";
            }

            return GetStringOfEnumerable(orders);
        }

        /// <summary>
        /// Checks if user exists.
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>bool</returns>
        private bool UserExists(int userId)
        {
            var userIds = Repo.GetAllUsers().Select(u => u.Id);
            if (userIds.Contains(userId))
                return true;
            return false;
        }
        /// <summary>
        /// Changes the order status.
        /// </summary>
        /// <returns></returns>
        public string ChangeOrderStatus()
        {
            Console.WriteLine("Input ID of the order:");
            int orderId = Convert.ToInt32(Console.ReadLine());

            Order order = Repo.GetOrderById(orderId);
            if (order is null)
            {
                return "No order with such ID!";
            }

            Console.WriteLine("Select status id you want this order to have:\n" +
                               "1)New\n" +
                               "2)Canceled by the administrator\n" +
                               "3)PaymentReceived\n" +
                               "4)Sent\n" +
                               "5)Complete");
            OrderStatus status;
            switch (Console.ReadLine())
            {
                case "1":
                    status = OrderStatus.New;
                    break;
                case "2":
                    status = OrderStatus.CanceledByAdmin;
                    break;
                case "3":
                    status = OrderStatus.PaymentReceived;
                    break;
                case "4":
                    status = OrderStatus.Sent;
                    break;
                case "5":
                    status = OrderStatus.Complete;
                    break;
                default:
                    return "Invalid status!";
            }
            Repo.SetNewOrderStatus(orderId, status);
            return "Status changed.";

        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Dictionary<string, Func<string>> GetOptionDict()
        {
            var dict = new Dictionary<string, Func<string>>();

            dict.Add("1", SeeUsersInfo);
            dict.Add("2", ChangeUserPassword);
            dict.Add("3", SeeProducts);

            dict.Add("4", FindProdByName);
            dict.Add("5", AddToCart);
            dict.Add("6", ShowCart);
            dict.Add("7", ConfirmOrder);
            dict.Add("8", EmptyCart);

            dict.Add("9", AddProduct);
            dict.Add("10", ModifyProduct);
            dict.Add("11", SeeOrdersOfUser);
            dict.Add("12", ChangeOrderStatus);
            dict.Add("13", LogOut);
            dict.Add("14", Exit);

            return dict;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PrintOptions()
        {
            Console.WriteLine("1) See users info");
            Console.WriteLine("2) Change user's password");
            Console.WriteLine("3) See products");

            Console.WriteLine("4) Find product by name");
            Console.WriteLine("5) Add product to cart");
            Console.WriteLine("6) Show cart");
            Console.WriteLine("7) Confirm order");
            Console.WriteLine("8) Empty cart");


            Console.WriteLine("9) Add product");
            Console.WriteLine("10) Modify product");
            Console.WriteLine("11) See orders of user");
            Console.WriteLine("12) Change order status");
            Console.WriteLine("13) Log Out");
            Console.WriteLine("14) Exit");
        }
    }
}

