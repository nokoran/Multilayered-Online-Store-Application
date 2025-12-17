using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ConsoleEShop;
using Xunit;
using ConsoleEShop.Models;
using Moq;
using ConsoleEShop.Consoles;
using System.Linq;
using Application.Menus;
using Xunit.Abstractions;

namespace ConsoleEShop.Tests
{
    public class UserMenuTests
    {
        private readonly ITestOutputHelper _testOutputHelper;
        static User User = new User ("email2@test.com", "pass0", false);

        static List<Order> orders = new List<Order>()
        {
            new Order
            {
                UserId = User.Id,
                Items = new List<OrderItem>()
                {
                    new OrderItem(new Product {Name = "prod5", Price = 5.99M}) {Quantity = 1}
                }
            }
        };
        static List<Product> SampleProducts = new List<Product>()
        {
            new Product { Name = "prod0", Price = 0.99M },
            new Product { Name = "prod1", Price = 1.99M }
        };

        public UserMenuTests(ITestOutputHelper testOutputHelper)
        {
            _testOutputHelper = testOutputHelper;
        }

        [Fact]
        public void SeeProducts_ReturnesListOfProducts()
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetAllProducts()).Returns(SampleProducts);
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(), User);
            string expected = SampleProducts[0].ToString() + "\n"
            + SampleProducts[1].ToString() + "\n";

            //Act
            string actual = userMenu.SeeProducts();

            //Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("prod0", 0)]
        [InlineData("prod1", 1)]
        public void FindProdByName_ValidInput_ReturnsListOfProducts(string name, int num)
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetProductByName(name)).Returns(SampleProducts[num]);
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { name }), User);

            var expected = SampleProducts[num].ToString();

            //Act
            string actual = userMenu.FindProdByName();

            //Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void FindProdByName_InvalidInput_ReturnsString()
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetProductByName("Pseude-Input")).Returns(default(Product));
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { "Pseude-Input" }), User);

            var expected = "There is no such product in the store.";

            //Act
            string actual = userMenu.FindProdByName();

            //Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("prod0", "New Item Added")]
        [InlineData("prod3", "There is no such product in the store.")]
        public void AddToCart_WorksCorrectly(string name, string message)
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetProductByName(name)).Returns(SampleProducts.Find(p => p.Name == name));
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { name }), User);
            var expected = message;
            
            //Act
            string actual = userMenu.AddToCart();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void AddToCart_QuantityIncreased()
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetProductByName("prod1")).Returns(SampleProducts.Find(p => p.Name == "prod1"));
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { "prod1", "prod1" }), User);
            var expected = "Quantity Increased by 1";
            userMenu.AddToCart();
            
            //Act
            string actual = userMenu.AddToCart();
            
            //Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ShowCart_ReturnsCorrectString_Empty()
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(), User);
            
            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);
            var expected = "Cart is empty.";
        
            //Act
            userMenu.ShowCart();
            string actual = stringWriter.ToString().Trim();
        
            //Assert
            Assert.Equal(expected, actual);
            
        }
        
        [Fact]
        public void ShowCart_ReturnsCorrectString_NotEmpty()
        {
            string test = "prod1";
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetProductByName(test)).Returns(SampleProducts.Find(p => p.Name == test));
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { test }), User);
            
            userMenu.AddToCart();
            var expected = "Product: 'prod1', Quantity: 1";
        
            //Act
            string actual = userMenu.ShowCart().Trim();
        
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ConfirmOrder_ReturnsCorrectString_Empty()
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(), User);
            
            var expected = "Your cart is empty.";
        
            //Act
            string actual = userMenu.ConfirmOrder().Trim();
        
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ConfirmOrder_ReturnsCorrectString_NoMoney()
        {
            string test = "prod1";
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetProductByName(test)).Returns(SampleProducts.Find(p => p.Name == test));
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { test }), User);
            User.balance = 0;
            userMenu.AddToCart();
            
            var expected = "There is not enough money on your balance";
        
            //Act
            string actual = userMenu.ConfirmOrder().Trim();
        
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ConfirmOrder_ReturnsCorrectString_AllGood()
        {
            string test = "prod1";
            User.balance = 10M;
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetProductByName(test)).Returns(SampleProducts.Find(p => p.Name == test));
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { test }), User);
            userMenu.AddToCart();
            var expected = "You successfuly created an order. Money withdrawn." + "\n" + 
                           "Please let us know as soon as you receive it.";
        
            //Act
            string actual = userMenu.ConfirmOrder().Trim();
        
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void EmptyCart_WorksCorrectly()
        {
            string test = "prod1";
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetProductByName(test)).Returns(SampleProducts.Find(p => p.Name == test));
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { test }), User);
            userMenu.AddToCart();
            
            var expected = "Your cart is empty.";
        
            //Act
            string actual = userMenu.EmptyCart().Trim();
        
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void SeeOrderHistory_WorksCorrectly()
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetOrdersByUserId(User.Id))
                .Returns(orders.Where(a => a.UserId == User.Id).ToList());
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(), User);

            string expected = $"Order ID: {orders[0].Id}\nprod5 x1\nTotal Price: 5,99\nStatus: New\n\n";

            
            //Act
            string actual = userMenu.SeeOrderHistory();
        
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void SetStatusReceived_WrongInput_FormatEx()
        {
            string id = "test";
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id }), User);
            var expected = "Not valid Id!";
            
            //Act
            string actual = userMenu.SetStatusReceived();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void SetStatusReceived_WrongInput_OutOfRangeEx()
        {
            string id = "2147483648";
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id }), User);
            var expected = "outside the range of the Int32 type.";
            
            //Act
            string actual = userMenu.SetStatusReceived();
            
            //Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void SetStatusReceived_NoSuchOrder()
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetOrdersByUserId(User.Id)).Returns(orders.Where(a => a.UserId == User.Id).ToList());
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { "10" }), User);

            var expected = "There is no order in your history with such ID.";
                
            //Act
            string actual = userMenu.SetStatusReceived();
        
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void SetStatusReceived_AllGood()
        {
            int id = orders[0].Id;
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetOrdersByUserId(User.Id)).Returns(orders.Where(a => a.UserId == User.Id).ToList());
            mokedRepository.Setup(funk => funk.GetOrderById(id)).Returns(orders.FirstOrDefault(ord => ord.Id == id));
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { id.ToString() }), User);

            var expected = $"Status 'Received' set to order with ID {id}";
                
            //Act
            string actual = userMenu.SetStatusReceived();
            orders[0].status = OrderStatus.New;
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void CancelOrder_WrongInput_FormatEx()
        {
            string id = "test";
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id }), User);
            var expected = "Not valid Id!";
            
            //Act
            string actual = userMenu.CancelOrder();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void CancelOrder_WrongInput_OutOfRangeEx()
        {
            string id = "2147483648";
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id }), User);
            var expected = "outside the range of the Int32 type.";
            
            //Act
            string actual = userMenu.CancelOrder();
            
            //Assert
            Assert.Equal(expected, actual);
        }

        
        [Fact]
        public void CancelOrder_NoSuchOrder()
        {
            //Arange
            var id = "10";
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetOrdersByUserId(User.Id)).Returns(orders.Where(a => a.UserId == User.Id).ToList());
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { id }), User);

            var expected = "There is no order in your history with such ID.";
                
            //Act
            string actual = userMenu.CancelOrder();
        
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void CancelOrder_AllGood()
        {
            int id = orders[0].Id;
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetOrdersByUserId(User.Id)).Returns(orders.Where(a => a.UserId == User.Id).ToList());
            mokedRepository.Setup(funk => funk.GetOrderById(id)).Returns(orders.FirstOrDefault(ord => ord.Id == id));
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { id.ToString() }), User);
            _testOutputHelper.WriteLine(User.ToString());
            foreach (var or in mokedRepository.Object.GetOrdersByUserId(User.Id))
            {
                _testOutputHelper.WriteLine(or.ToString());
            }
            var expected = $"Order with ID {id} cancelled. Money returned";
                
            //Act
            string actual = userMenu.CancelOrder();
            orders[0].status = OrderStatus.New;
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void CancelOrder_CancelImpossible()
        {
            int id = orders[0].Id;
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetOrdersByUserId(User.Id)).Returns(orders.Where(a => a.UserId == User.Id).ToList());
            mokedRepository.Setup(funk => funk.GetOrderById(id)).Returns(orders.FirstOrDefault(ord => ord.Id == id));
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { id.ToString() }), User);

            var expected = "You can't cancel this order";
                
            //Act
            orders[0].status = OrderStatus.Received;
            string actual = userMenu.CancelOrder();
            orders[0].status = OrderStatus.New;
            //Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ChangePassword_Returns_WrongPassword()
        {
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { "0" }), User);

            var expected = "Wrong password";
                
            //Act
            string actual = userMenu.ChangePassword();
        
            //Assert
            Assert.Equal(expected, actual);

        }
        
        [Fact]
        public void ChangePassword_Returns_PasswordChanged()
        {
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { "pass0", "pass0" }), User);
        
            var expected = "Password changed.";
                
            //Act
            string actual = userMenu.ChangePassword();
        
            //Assert
            Assert.Equal(expected, actual);
        
        }

        [Fact]
        public void CheckBalance_WorksCorrectly()
        {
            User.balance = 10M;
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { "pass0", "pass0" }), User);
        
            var expected = "Your balance is 10";
                
            //Act
            string actual = userMenu.CheckBalance();
        
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void Exit_ReturnsMessage()
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(), User);
            var expected = "Closing...";

            //Act
            var actual = userMenu.Exit();

            //Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void Exit_SetsIsActiveToFalse()
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(), User);

            //Act
            userMenu.Exit();

            //Assert
            Assert.False(userMenu.IsActive);
        }
        
        [Fact]
        public void LogOut_ReturnsCorrectString()
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            UserMenu userMenu = new UserMenu(mokedRepository.Object, new TestConsoleWrapper(), User);
            var expected = "Logging Out...";
            //Act
            var actual = userMenu.LogOut();

            //Assert
            Assert.Equal(expected, actual);
        }
    }
}