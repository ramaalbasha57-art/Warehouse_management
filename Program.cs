//تجربة المستودع 
using System.ComponentModel.Design;
using warehousApp.Application.Services;
using warehousApp.Domain.Enums;
using warehousApp.Domain.Models;
using warehousApp.Infrastructure.Repostories;
using WarehouseApp1.Application.Services;
using WarehouseApp1.Presentation.Menus;

//var repo = new JsonRepositoy<User>("json/users.json");
//var Users = repo.GetAll();

//Users.Add(
//    new User
//    {
//        Id = 3,
//        Username = "name",
//        Password = "111",
//        Role = UserRole.Admin

//    });
//repo.SaveAll(Users);
//Console.WriteLine("DONE");
//تجربة تسجيل الدخول 

//var repo = new JsonRepositoy<User>("json/users.json");
//var auth = new AuthServices(repo);
//try
//{

//    var user = auth.Login("name", "111");
//    Console.WriteLine($"Welcome {user.Username} ({user.Role})");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);

//}

var repo = new JsonRepositoy<User>("json/users.json");
// products 
var productrepo = new JsonRepositoy<Product>("json/products.json");
var productService = new ProductService(productrepo);
// cart 
var cartService = new CartService();
var authServices = new AuthServices(repo);
var userService = new UserService(repo);
//order 
var orderRepo = new JsonRepositoy<Order>("json/orders.json");
var orderService = new OrderService(orderRepo);
// invoice 
var invoiceService = new InvoiceService();
// Category 
var categoryRepo = new JsonRepositoy<Category>("json/Category.json");
var categoryService = new CategoryService(categoryRepo);
// Report 
var reportService = new ReportService(orderRepo);



var menu = new MenuService(
    authServices,
    userService , 
    productService , 
    cartService ,
    orderService ,
    invoiceService,
    categoryService,
    reportService
    );
menu.Start();
