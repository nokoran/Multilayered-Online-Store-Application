using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConsoleEShop.Models
{
    public class Order
    {
        private static int _nextId = 0;
        public int Id { get; }
        public int UserId { get; set; }
        public List<OrderItem> Items { get; set; } = null!;
        public OrderStatus status { get; set; } = OrderStatus.New;

        /// <summary>
        /// Gets total price of products in order.
        /// </summary>
        public decimal TotalPrice
        {
            get
            {
                return Items.Sum(item => item.product.Price * item.Quantity);
            }
        }
        public Order()
        {
            Id = IncrNextID();
        }

        public static int IncrNextID()
        {
            int temp = _nextId;
            _nextId++;
            return temp;
        }

        public override string ToString()
        {
            StringBuilder bld = new StringBuilder();
            bld.Append($"Order ID: {Id}" + "\n");
            foreach (OrderItem item in Items)
                bld.Append($"{item.product.Name} x{item.Quantity}" + "\n");
            bld.Append($"Total Price: {TotalPrice}" + "\n");
            bld.Append($"Status: {status}" + "\n");
            return bld.ToString();
        }
    }
    public enum OrderStatus
    {
        New,
        CanceledByAdmin,
        PaymentReceived,
        Sent,
        Received,
        Complete,
        CanceledByUser
    }
}
