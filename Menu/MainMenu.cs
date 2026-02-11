using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HApp.Model;
using HApp.Service;

namespace HApp.Menu
{
    public partial class MainMenu
    {
        BookingService bookingService = new BookingService();
        RoomService roomService = new RoomService();
        CategoryService categoryService = new CategoryService();
        UserService userService = new UserService();
        CustomerService customerService = new CustomerService();
        public void Start()
        {
            Console.WriteLine("1. Register\n2. Login\n#. Exit");
            string opt = Console.ReadLine();
            if(opt == "1")
            {
                RegisterMenu();
                Start();
            }
            else if(opt == "2")
            {
                LoginMenu();
            }
            else if(opt == "#")
            {
                Console.WriteLine("Thanks");
            }
            else
            {
                Console.WriteLine("invalid input");
                Start();
            }
        }

        public void RegisterMenu()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Address: ");
            string address = Console.ReadLine();
            Console.Write("Phone: ");
            string phone = Console.ReadLine();

            var response = customerService.RegisterCustomer(email,password,name,address,phone);
            if(response == null)
            {
                Console.WriteLine("registration failed");
            }
            else
            {
                Console.WriteLine("registration successful");
            }
        }

        public void LoginMenu()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            var response = userService.Login(email, password);
            if(response == null)
            {
                Console.WriteLine("invalid cridentials");
            }
            else
            {
                if(response.Role == "super_admin")
                {
                    Console.WriteLine("welcme super admin");
                    AdminStart();
                }
                else
                {
                    Console.WriteLine("welcme customer");
                    CustomerStart();
                }
            }
        }
    }
}