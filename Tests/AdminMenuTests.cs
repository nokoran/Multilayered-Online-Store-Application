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
    public class AdminMenuTests
    {

        private static List<User> Users = new List<User>()
        {
            new User ("admin@test.com", "qwerty", true),
            
            new User ("email3@test.com", "pass0", false),
            new User ("email4@test.com", "pass0", false)
        };

        private static User User = Users[0];
        static User UserTest = Users[1];
        static User UserTest2 = Users[2];
        static List<Order> orders = new List<Order>()
        {
            new Order
            {
                UserId = UserTest.Id,
                Items = new List<OrderItem>()
                {
                    new OrderItem(new Product {Name = "prod5", Price = 5.99M}) {Quantity = 1}
                }
            },
            new Order
            {
                UserId = 0,
                Items = new List<OrderItem>()
                {
                    new OrderItem(new Product {Name = "prod6", Price = 2.99M}) {Quantity = 1}
                }
            }
        };
        static List<Product> SampleProducts = new List<Product>()
        {
            new Product { Name = "prod0", Price = 0.99M },
            new Product { Name = "prod1", Price = 1.99M }
        };


        [Fact]
        public void SeeUsersInfo_WorksCorrectly()
        {
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetAllUsers()).Returns(new List<User>(){User});
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(), User);
            var expected = $"Id: {User.Id}, Email: admin@test.com, password: qwerty, Role: Admin\n";
            
            //Act
            string actual = adminMenu.SeeUsersInfo();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ChangeUserPassword_WrongInput_FormatEx()
        {
            string id = "test";
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id }), User);
            var expected = "Not valid Id!";
            
            //Act
            string actual = adminMenu.ChangeUserPassword();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ChangeUserPassword_WrongInput_OutOfRangeEx()
        {
            string id = "2147483648";
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id }), User);
            var expected = "outside the range of the Int32 type.";
            
            //Act
            string actual = adminMenu.ChangeUserPassword();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ChangeUserPassword_WrongInput_NoSuchUser()
        {
            string id = "2147483643";
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetUserById(Int32.Parse(id))).Returns((User) null);
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id }), User);
            var expected = "No user with such ID";
            
            //Act
            string actual = adminMenu.ChangeUserPassword();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ChangeUserPassword_WrongInput_WrongPassFormat()
        {
            string id = UserTest.Id.ToString();
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetUserById(Int32.Parse(id))).Returns(UserTest);
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id, null }), User);
            var expected = "Invalid password!";
            
            //Act
            string actual = adminMenu.ChangeUserPassword();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ChangeUserPassword_AllGood()
        {
            string id = UserTest.Id.ToString();
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetUserById(Int32.Parse(id))).Returns(UserTest);
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id, "pass1" }), User);
            var expected = "Password changed.";
            
            //Act
            string actual = adminMenu.ChangeUserPassword();
            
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
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { name }), User);
            var expected = message;
            
            //Act
            string actual = adminMenu.AddToCart();
            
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
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(), User);
            
            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);
            var expected = "Cart is empty.";
        
            //Act
            adminMenu.ShowCart();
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
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { test }), User);
            
            adminMenu.AddToCart();
            var expected = "Product: 'prod1', Quantity: 1";
        
            //Act
            string actual = adminMenu.ShowCart().Trim();
        
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ConfirmOrder_ReturnsCorrectString_Empty()
        {
            //Arange
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(), User);
            
            var expected = "Your cart is empty.";
        
            //Act
            string actual = adminMenu.ConfirmOrder().Trim();
        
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
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { test }), User);
            User.balance = 0;
            adminMenu.AddToCart();
            
            var expected = "There is not enough money on your balance";
        
            //Act
            string actual = adminMenu.ConfirmOrder().Trim();
            User.balance = 10M;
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
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { test }), User);
            adminMenu.AddToCart();
            var expected = "You successfuly created an order. Money withdrawn." + "\n" + 
                           "Please let us know as soon as you receive it.";
        
            //Act
            string actual = adminMenu.ConfirmOrder().Trim();
        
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
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>() { test }), User);
            adminMenu.AddToCart();
            
            var expected = "Your cart is empty.";
        
            //Act
            string actual = adminMenu.EmptyCart().Trim();
        
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void AddProduct_WrongInput_Price()
        {
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ "test", "-1" }), User);
            var expected = "Invalid price!";
            
            //Act
            string actual = adminMenu.AddProduct();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void AddProduct_WrongInput_Error()
        {
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.AddProduct(It.IsAny<Product>())).Returns(false);
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ "test", "1" }), User);
            var expected = "Name is invalid or already taken!";
            
            //Act
            string actual = adminMenu.AddProduct();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void AddProduct_AllGood()
        {
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.AddProduct(It.IsAny<Product>())).Returns(true);
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ "test", "1" }), User);
            var expected = "Product added.";
            
            //Act
            string actual = adminMenu.AddProduct();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ModifyProduct_WrongInput_NoSuchProd()
        {
            string id = "100";
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetProductById(Int32.Parse(id))).Returns((Product) null);
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id }), User);
            var expected = "No product with such ID";
            
            //Act
            string actual = adminMenu.ModifyProduct();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ModifyProduct_WrongInput_Price()
        {
            string id = "0";
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetProductById(Int32.Parse(id))).Returns(SampleProducts[Int32.Parse(id)]);
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id, "test", "-1" }), User);
            var expected = "Invalid price!";
            
            //Act
            string actual = adminMenu.ModifyProduct();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ModifyProduct_Fail()
        {
            string id = "0";
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetProductById(Int32.Parse(id))).Returns(SampleProducts[Int32.Parse(id)]);
            mokedRepository.Setup(funk => funk.UpdateProduct(It.IsAny<int>(), It.IsAny<Product>())).Returns(false);
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id, "test", "1" }), User);
            var expected = "Invalid product data";
            
            //Act
            string actual = adminMenu.ModifyProduct();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ModifyProduct_Success()
        {
            string id = "0";
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetProductById(Int32.Parse(id))).Returns(SampleProducts[Int32.Parse(id)]);
            mokedRepository.Setup(funk => funk.UpdateProduct(It.IsAny<int>(), It.IsAny<Product>())).Returns(true);
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id, "test", "1" }), User);
            var expected = "Product changed.";
            
            //Act
            string actual = adminMenu.ModifyProduct();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void SeeOrdersOfUser_NoSuchUser()
        {
            string id = (UserTest2.Id + 1).ToString();
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetAllUsers()).Returns(new List<User>(){UserTest});
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id }), User);
            var expected = "No user with such Id!";
            
            //Act
            string actual = adminMenu.SeeOrdersOfUser();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void SeeOrdersOfUser_NoPurchases()
        {
            string id = UserTest2.Id.ToString();
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetAllUsers()).Returns(Users);
            mokedRepository.Setup(funk => funk.GetOrdersByUserId(Int32.Parse(id))).Returns(new List<Order>());
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id }), User);
            var expected = "User hasn't made any purchase yet.";
            
            //Act
            string actual = adminMenu.SeeOrdersOfUser();
            
            //Assert
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void SeeOrdersOfUser_Success()
        {
            int id = UserTest.Id;
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetAllUsers()).Returns(new List<User>(){UserTest});
            mokedRepository.Setup(funk => funk.GetOrdersByUserId(id)).
                Returns(orders.Where(i => i.UserId == id).Select(o => o).ToList());
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object, new TestConsoleWrapper(new List<string>(){ id.ToString() }), User);
            var expected = $"Order ID: {orders[0].Id}\nprod5 x1\nTotal Price: 5,99\nStatus: New\n\n";
            
            //Act
            string actual = adminMenu.SeeOrdersOfUser();
            
            //Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ChangeOrderStatus_ReturnsMessage_NoOrder()
        {
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetOrderById(Int32.MaxValue)).Returns((Order) null);
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object,
                new TestConsoleWrapper(new List<string>(){Int32.MaxValue.ToString()}), User);
            string expected = "No order with such ID!";

            string actual = adminMenu.ChangeOrderStatus();
            
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ChangeOrderStatus_ReturnsMessage_InvalidStatus()
        {
            int id = orders[0].Id;
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetOrderById(id)).Returns(orders[0]);
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object,
                new TestConsoleWrapper(new List<string>(){id.ToString(), "10"}), User);
            string expected = "Invalid status!";

            string actual = adminMenu.ChangeOrderStatus();
            
            Assert.Equal(expected, actual);
        }
        
        [Fact]
        public void ChangeOrderStatus_Success()
        {
            int id = orders[0].Id;
            Mock<IRepository> mokedRepository = new Mock<IRepository>();
            mokedRepository.Setup(funk => funk.GetOrderById(id)).Returns(orders[0]);
            mokedRepository.Setup(funk => funk.SetNewOrderStatus(id, OrderStatus.CanceledByAdmin)).Returns(true);
            AdminMenu adminMenu = new AdminMenu(mokedRepository.Object,
                new TestConsoleWrapper(new List<string>(){id.ToString(), "2"}), User);
            string expected = "Status changed.";

            string actual = adminMenu.ChangeOrderStatus();
            orders[0].status = OrderStatus.New;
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