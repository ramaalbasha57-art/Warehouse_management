using System;
using warehousApp.Application.Services;
using warehousApp.Core.Helper;
using warehousApp.Domain.Enums;
using warehousApp.Domain.Models;
using WarehouseApp1.Application.Services;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;


namespace WarehouseApp1.Presentation.Menus
{
    public class MenuService
    {
        private readonly AuthServices _authService;
        //user ........... 
        private readonly UserService _userService;

        // product...........
        private readonly ProductService _productService;
        //cart ...........
        private readonly CartService _cartService;
        // order 
        private readonly OrderService _orderService;
        // invoice 
        private readonly InvoiceService _invoiceService;
        //Category
        private readonly CategoryService _categoryService;
        // Report
        private readonly ReportService _reportService;


        public MenuService(
            AuthServices authService, 
            UserService userService, 
            ProductService product, 
            CartService cartService,
            OrderService orderService,
            InvoiceService invoiceService,
            CategoryService categoryService,
            ReportService reportService
            )
        {
            _authService = authService;
            _userService = userService;
            _productService = product;
            _cartService = cartService;
            _orderService = orderService;
            _invoiceService = invoiceService;
            _categoryService = categoryService;
            _reportService = reportService;
        }


        public void Start()
        {
            Console.Clear();
            Console.WriteLine("Warehous system");
            Console.WriteLine("Username : ");
            var username = Console.ReadLine();
            Console.WriteLine("Password : ");
            var password = Console.ReadLine();
            try
            {
                var user = _authService.Login(username, password);
                ShowMenuRole(user);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("press any key to try again ... ");
                Console.ReadLine();
                Start();
            }
        }
        public void ShowMenuRole(User user)
        {
            Console.Clear();
            Console.WriteLine($"Welcome {user.Username} ({user.Role})");

            switch (user.Role)
            {
                case UserRole.Admin:
                    ShowAdminMenu();
                    break;

                case UserRole.Employee:
                    ShowEmployeeMenu();
                    break;

                default:
                    Console.WriteLine("No Menu Availbile ");
                    break;


            }

        }
private void ShowAdminMenu()
        {
            Console.WriteLine(" Admin Menu ");
            Console.WriteLine("1. View Users");
            Console.WriteLine("2. Add User");
            Console.WriteLine("3. Update User");
            Console.WriteLine("4. Delete User");
            Console.WriteLine("5. Manage Products");
            Console.WriteLine("6. Manage Category");
            Console.WriteLine("7. Report");
            Console.WriteLine("0. Logout");
            //..................
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    ViewUsersScreen();
                    break;
                case "2":
                    AddUser();
                    break;
                case "3":
                    UpdateUser();
                    break;
                case "4":
                    DeleteUser();
                    break;
                case "5":
                    ShowProductMenu();
                    break;
                case "6":
                    ManageCategory();
                    break;
                case "7":
                    ManageReport();
                    break;
                case "0":
                    Start();
                    break;
                default:
                    Console.WriteLine("Invalid choice");
                    Console.ReadKey();
                    ShowAdminMenu();
                    break;
            }
        }
        // user options
        private void ViewUser()
        {
            Console.Clear();
            var users = _userService.GetAll();
            Console.WriteLine(" Users ");
            foreach (var u in users)
                Console.WriteLine($"{u.Id} - {u.Username} ({u.Role})");


        }
        private void AddUser()
        {
            Console.Clear();
            Console.WriteLine("Username :");
            var username = Console.ReadLine();
            // يسمح بالمسافات على الأقل حرفين 
            if (!InputVaidator.IsValidName(username!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                ShowAdminMenu();
                return;
            }
            Console.WriteLine("Password :");
            var password = Console.ReadLine();
            Console.WriteLine("Role (1=Admin, 2=Employee): ");
            var roleInput = Console.ReadLine();
            var role = roleInput == "1" ? UserRole.Admin : UserRole.Employee;
            _userService.Add(username!, password!, role);
            Console.WriteLine("User added successfully!");
            Console.WriteLine("press any key");
            Console.ReadKey();
            ShowAdminMenu();
        }
        private void UpdateUser()
        {
            Console.Clear();
            ViewUser();
            Console.Write(" Enter User ID to update: ");
            var id = int.Parse(Console.ReadLine()!);
            Console.Write("New Username: ");
            var username = Console.ReadLine();
            if (!InputVaidator.IsValidName(username!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                ShowAdminMenu();
                return;
            }
            Console.Write("New Password: ");
            var password = Console.ReadLine();
            Console.Write("Role (1=Admin, 2=Employee): ");
            var roleInput = Console.ReadLine();
            var role = roleInput == "1" ? UserRole.Admin : UserRole.Employee;
            _userService.Update(id, username!, password!, role);
            Console.WriteLine("User updated successfully!");
            Console.ReadKey();
            ShowAdminMenu();

        }
        private void DeleteUser()
        {

            Console.Clear();
            ViewUser();

            Console.Write("\nEnter User ID to delete: ");
            var id = int.Parse(Console.ReadLine()!);

            _userService.Delete(id);

            Console.WriteLine("User deleted successfully!");
            Console.ReadKey();
            ShowAdminMenu();
        }
        private void ViewUsersScreen()
        {
            Console.Clear();
            ViewUser();

            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
            ShowAdminMenu();
        }

        //.......................
        //products.............
        private void ShowProductMenu()
        {
            Console.Clear();
            Console.WriteLine("--- Products ---");
            Console.WriteLine("1. View Products");
            Console.WriteLine("2. Add Product");
            Console.WriteLine("3. Update Product");
            Console.WriteLine("4. Delete Product");
            Console.WriteLine("0. Back");

            Console.Write("\nChoose option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ViewProductScreen(); break;
                case "2": AddProduct(); break;
                case "3": UpdateProduct(); break;
                case "4": DeleteProduct(); break;
                case "0": ShowAdminMenu(); break;
                default:
                    Console.WriteLine("Invalid choice");
                    Console.ReadKey();
                    ShowProductMenu();
                    break;
            }
        }
        // vew product
        private void ViewProducts()
        {
            var products = _productService.GetAll();

            Console.WriteLine("Products");
            foreach (var p in products)
                Console.WriteLine($"{p.Id} - {p.Name} | {p.Price} | Qty: {p.Quantity}");

        }
        // add product
        private void AddProduct()
        {
            Console.Clear();
            Console.Write("Name: ");
            var name = Console.ReadLine();
            if (!InputVaidator.IsValidName(name!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                ShowAdminMenu();
                return;
            }

            Console.Write("Price: ");
            var priceinput = Console.ReadLine();
            // يسمح بالفاصلة العشرية حتى رقمين بعد الفاصلة مع الأرقام الموجبة 
            if (!InputVaidator.IsValidPrice(priceinput!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                ShowAdminMenu();
                return;
            }
            var price = decimal.Parse(priceinput!);

            Console.Write("Quantity: ");
            var qtyinput = Console.ReadLine();
            // عدد صحيح موجب أكبر من صفر ععدد موجود 
            if (!InputVaidator.IsValidQuantity(qtyinput!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                ShowAdminMenu();
                return;
            }
            var qty = int.Parse(qtyinput!);


            _productService.Add(name!, price, qty);

            Console.WriteLine("Product added!");
            Console.ReadKey();
            ShowProductMenu();
        }
        //update product 
        private void UpdateProduct()
        {
            Console.Clear();
            ViewProducts();

            Console.Write("\nEnter Product ID: ");
            var id = int.Parse(Console.ReadLine()!);

            Console.Write("New Name: ");
            var name = Console.ReadLine();
            if (!InputVaidator.IsValidName(name!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                ShowAdminMenu();
                return;
            }

            Console.Write("New Price: ");
            var priceinput = Console.ReadLine();
            // يسمح بالفاصلة العشرية حتى رقمين بعد الفاصلة مع الأرقام الموجبة 
            if (!InputVaidator.IsValidPrice(priceinput!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                ShowAdminMenu();
                return;
            }
            var price = decimal.Parse(priceinput!);
            Console.Write("New Quantity: ");
            var qtyinput = Console.ReadLine();
            // عدد صحيح موجب أكبر من صفر ععدد موجود 
            if (!InputVaidator.IsValidQuantity(qtyinput!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                ShowAdminMenu();
                return;
            }
            var qty = int.Parse(qtyinput!);
            _productService.Update(id, name!, price, qty);

            Console.WriteLine("Product updated!");
            Console.ReadKey();
            ShowProductMenu();
        }
        // delete product 
        private void DeleteProduct()
        {
            Console.Clear();
            ViewProducts();

            Console.Write("\nEnter Product ID to delete: ");
            var id = int.Parse(Console.ReadLine()!);

            _productService.Delete(id);

            Console.WriteLine("Product deleted!");
            Console.ReadKey();
            ShowProductMenu();
        }
        // view product screen 
        private void ViewProductScreen()
        {
            Console.Clear();
            ViewProducts();
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
            ShowProductMenu();
        }
        // Manage Category
        private void ManageCategory()
        {
            Console.Clear();
            Console.WriteLine("--- Categorys ---");
            Console.WriteLine("1. View Category");
            Console.WriteLine("2. Add Category");
            Console.WriteLine("3. Delete Category");
            Console.WriteLine("0. Back");

            Console.Write("\nChoose option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ViewCategoryScreen(); break;
                case "2": AddCategory(); break;
                case "3": DeleteCategory(); break;
                case "0": ShowAdminMenu(); break;
                default:
                    Console.WriteLine("Invalid choice");
                    Console.ReadKey();
                    ManageCategory();
                    break;
            }
        }
        // view Category 
        private void ViewCategory() { 
            Console.Clear();
            var categorys = _categoryService.GetAll();

            foreach( var c in categorys)
                Console.WriteLine($"{c.Id} | {c.Name}");

            //Console.ReadKey();
            //ManageCategory();

        }
        // Add Category
        private void AddCategory()
        {
            Console.Clear();
            Console.WriteLine("Category name : ");
            var name = Console.ReadLine();
            if (!InputVaidator.IsValidName(name!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                ShowAdminMenu();
                return;
            }
            _categoryService.Add(name!);
            Console.WriteLine(" Category added ");
            Console.WriteLine("press any key ");
            Console.ReadKey();
            ManageCategory();
        }
        // Delete Category 
        private void DeleteCategory()
        {
            Console.Clear();
            ViewCategory();
            Console.WriteLine(" Enter ID To Delete ");
            var id =int.Parse(Console.ReadLine()!);
            _categoryService.Delete(id!);
            Console.WriteLine("Deleted done");
            Console.ReadKey();
            ManageCategory();
        }
        // view category screen
       private void ViewCategoryScreen()
        {
            Console.Clear();
            ViewCategory();
            Console.WriteLine("prees nay key");
            Console.ReadKey();
            ManageCategory();

        }
        // ManageReport
        private void ManageReport()
        {
            Console.Clear();
            Console.WriteLine("--- Report ---");
            Console.WriteLine("1. Monthly Sales Report");
            Console.WriteLine("2. View All Orders ");
            Console.WriteLine("3. Search Orders By Customer Name");
            Console.WriteLine("0. Back");

            Console.Write("\nChoose option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": MonthlySalesReport(); break;
                case "2": ViewAllOrders(); break;
                case "3": SearchOrdersByCustomerName(); break;
                case "0": ShowAdminMenu(); break;
                default:
                    Console.WriteLine("Invalid choice");
                    Console.ReadKey();
                    ManageCategory();
                    break;
            }
        }
        //Monthly Sales Report
        private void MonthlySalesReport()
        {
            Console.Clear();
            Console.WriteLine("Enter Year : ");
            var year = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Enter Month (1,12)");
            var month = int.Parse(Console.ReadLine() !);

            var orders = _reportService.GetMonthlySales(year, month);
            var total = _reportService.GetMonthlyTotal(year, month);
            Console.WriteLine( $"Sales for {month}/{year}");
            Console.WriteLine("---------------------------");
            foreach(var o in orders)
                Console.WriteLine($"order #{o.Id} | Date: {o.Date} | Total: {o.TotalAmount}");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Total : {total}");
            Console.ReadKey();
            ManageReport();

        }
        // view all orders 
        private void ViewAllOrders() { 
            
        Console.Clear();
            var orders = _orderService.GetAll();
            Console.WriteLine("All Orders ");
            Console.WriteLine("---------------------");
            foreach (var o in orders)
                Console.WriteLine($"order #{o.Id} | Date: {o.Date} | Total: {o.TotalAmount}");
                Console.ReadKey();
             ManageReport();

        }
        // SearchOrdersByCustomerName
        private void SearchOrdersByCustomerName()
        {
            Console.Clear();
            Console.WriteLine("Enter Customer Name : ");
            var name = Console.ReadLine();
            if (!InputVaidator.IsValidName(name!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                ShowAdminMenu();
                return;
            }
            var orders = _reportService.GetReportByCustomerName(name!);

            if(!orders.Any() )
            {
                Console.WriteLine("NO Order Found ! ..");
            }
            else
            {
                foreach(var o in orders)
                    Console.WriteLine($"order #{o.Id} | Name : {o.CustomerName} | Date: {o.Date} | Total: {o.TotalAmount}");

            }
            Console.ReadKey (); 
            ManageReport();

        }





        // employee 
        private void ShowEmployeeMenu()
        {
            Console.Clear();
            Console.WriteLine("Employee Menu");
            Console.WriteLine("1 - View Products");
            Console.WriteLine("2 - Add To Cart");
            Console.WriteLine("3 - Remove item from cart");
            Console.WriteLine("4 - View Cart");
            Console.WriteLine("5 - Confirm Sale ");
            Console.WriteLine("0 - Logout");

            Console.Write("\nChoose option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewProductsForEmployee();
                    break;
                case "2":
                    AddToCart();
                    break;
                case "3":
                    RemoveItemFromCart();
                    break;
                case "4":
                    ViewCart();
                    break;
                case "5":
                    ConfirmSale();
                    break;
                case "0":
                    Start();
                    break;
                default:
                    Console.WriteLine("Invalid choice");
                    Console.ReadKey();
                    ShowEmployeeMenu();
                    break;
            }
        }
// view product for employee 
        private void ViewProductsForEmployee()
        {
            Console.Clear();
            var products = _productService.GetAll();
            Console.WriteLine("Available Products");
            foreach (var p in products)
                Console.WriteLine($"{p.Id} - {p.Name} | {p.Price} | Qty: {p.Quantity}");
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
            ShowEmployeeMenu();

        }
        // add to cart 
        private void AddToCart()
        {
            Console.Clear();
            var products = _productService.GetAll();

            foreach (var p in products)
                Console.WriteLine($"{p.Id} - {p.Name} | {p.Price} | Qty: {p.Quantity}");

            Console.Write("\nProduct ID: ");
            var id = int.Parse(Console.ReadLine()!);

            Console.Write("Quantity: ");
            var qtyinput = Console.ReadLine();
            // عدد صحيح موجب أكبر من صفر ععدد موجود 
            if (!InputVaidator.IsValidQuantity(qtyinput!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                ShowAdminMenu();
                return;
            }
            var qty = int.Parse(qtyinput!);
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                Console.WriteLine("Product not found");
                Console.ReadKey();
                ShowEmployeeMenu();
                return;
            }

            _cartService.Add(product, qty);

            Console.WriteLine("Added to cart");
            Console.ReadKey();
            ShowEmployeeMenu();
        }
        // viwe cart 
        private void ViewCart()
        {
            Console.Clear();
            Console.WriteLine("Cart");

            foreach (var item in _cartService.Items)
                Console.WriteLine($"{item.ProductName} x {item.Quantity} = {item.Total}");

            Console.WriteLine($"\nTotal: {_cartService.GetTotal()}");
            Console.ReadKey();
            ShowEmployeeMenu();
        }
        //Remove item from cart 
        private void RemoveItemFromCart()
        {
            Console.Clear();
            if (!_cartService.Items.Any())
            {
                Console.WriteLine("Cart is impty");
                Console.WriteLine(" Press any Key ");
                Console.ReadKey();
                ShowEmployeeMenu();
                return;
            }
            Console.WriteLine("Cart item");
            foreach(var item in _cartService.Items)
                Console.WriteLine($"{item.ProductId} - {item.ProductName} X {item.Quantity}");
            Console.WriteLine(" Enter Product ID to remove : ");
            var id = int.Parse(Console.ReadLine()!);
            _cartService.Remove(id);
            Console.WriteLine(" Item Removed From Cart");
            Console.WriteLine(" Press any Key ");
            Console.ReadKey();
            ShowEmployeeMenu();

        }
        // Confirm Sale 

        private void ConfirmSale()
        {
            Console.Clear() ;
            if (!_cartService.Items.Any())
            {
                Console.WriteLine("Cart is impty");
                Console.WriteLine(" Press any Key ");
                Console.ReadKey();
                ShowEmployeeMenu();
                return;
            }
            foreach (var item in _cartService.Items)
                Console.WriteLine($"{item.ProductId} - {item.ProductName} X {item.Quantity}");
            Console.WriteLine($"Total ; {_cartService.GetTotal()}");
            Console.WriteLine("Customer Name :");
            var CustomerName = Console.ReadLine();
            if (!InputVaidator.IsValidName(CustomerName!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                ShowAdminMenu();
                return;
            }
            Console.WriteLine("Conferm Sele? (y/n) ");
            var conferm = Console.ReadLine();
            if(conferm?.ToLower()!= "y")
            {
                ShowEmployeeMenu();
                return;
            }
            var order = _orderService.CreateOrder(
                _cartService.Items.ToList(),CustomerName!

                );
            foreach (var item in _cartService.Items)
                _productService.DecreaseStock(item.ProductId , item.Quantity);

            var invoice = _invoiceService.GenerateInvoice(order);
            Console.Clear();
            Console.WriteLine(invoice);

            Console.WriteLine("Sale Completed successfully ..");
            Console.WriteLine(" Press any Key ");
            Console.ReadKey();
            _cartService.Clear();
            ShowEmployeeMenu() ;
        }




    }
}


