using ConsoleEShop.Models;
using System.Collections.Generic;

namespace ConsoleEShop
{
    public interface IRepository
    {
        /// <summary>
        /// List of products.
        /// </summary>
        /// <returns></returns>
        List<Product> GetAllProducts();
        /// <summary>
        /// Gets product with corresponding name.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        Product GetProductByName(string name);
        /// <summary>
        /// Gets product with corresponding id.
        /// </summary>
        /// <param name="prodId"></param>
        /// <returns></returns>
        Product GetProductById(int prodId);
        /// <summary>
        /// Adds new product to product list.
        /// </summary>
        /// <param name="product"></param>
        /// <returns></returns>
        bool AddProduct(Product product);
        /// <summary>
        /// Changes product properties.
        /// </summary>
        /// <param name="prodId"></param>
        /// <param name="product"></param>
        /// <returns></returns>
        bool UpdateProduct(int prodId, Product product);
        /// <summary>
        /// Adds new order to order list.
        /// </summary>
        /// <param name="order"></param>
        void AddOrder(Order order);
        /// <summary>
        /// Gets orders with corresponding UserId.
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        List<Order> GetOrdersByUserId(int userId);
        /// <summary>
        /// Gets order with corresponding orderId.
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Order GetOrderById(int orderId);
        /// <summary>
        /// Sets new status to existing order.
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        bool SetNewOrderStatus(int orderId, OrderStatus status);

        /// <summary>
        /// Adds new user to user list.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <param name="IsAdmin"></param>
        /// <returns></returns>
        User AddUser(string email, string password, bool IsAdmin);
        /// <summary>
        /// Gets all users.
        /// </summary>
        /// <returns></returns>
        List<User> GetAllUsers();
        /// <summary>
        /// Gets users with corresponding id.
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        User GetUserById(int userId);
        /// <summary>
        /// Gets user with corresponding email.
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        User GetUserByEmail(string email);
        /// <summary>
        /// Changes user properties.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        bool UpdateUser(User user);
    }
}
