using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace HApp.Menu
{
    public partial class MainMenu
    {
        public void AdminStart()
        {
            Console.WriteLine("1. Create Category\n2. View Categories\n3. Create Room\n4. View Rooms\n5. View Bookings\n#. Go back");
            string input = Console.ReadLine();

                 if(input == "1")
            {
                CreateCategoryMenu();
                 AdminStart();
            }
            else if(input == "2")
            {
                ViewCategoryMenu();
                AdminStart();
            }
            else if(input == "3")
            {
                CreatRoomsMenu();
                AdminStart();
            }
            else if(input == "4")
            {
               ViewRoomsMenuu();
               AdminStart();
            }
             else if(input == "5")
            {
                ViewBookingMenu();
                AdminStart();
            }
            else if(input == "#")
            {
                Start();
            }
            else
            {
                Console.WriteLine("wrong input");
                CustomerStart();
            }
            
        }

        public void CreateCategoryMenu()
        {
             Console.WriteLine("Enter the category name: ");
             string name = Console.ReadLine();
             Console.WriteLine("Enter the category describtion: ");
             string describtion = Console.ReadLine();
             Console.WriteLine("Enter the price: ");
             decimal price = decimal.Parse(Console.ReadLine());


             categoryService.CreateCategory(name, describtion, price);


        }

        public void ViewCategoryMenu()
        {
            categoryService.GetCategories();
        }

        public void CreatRoomsMenu()
        {
            
             Console.WriteLine("Enter the Room number: ");
             int roomNumber = int.Parse(Console.ReadLine());
             Console.WriteLine("Enter the categoryid: ");
             int categoryid = int.Parse(Console.ReadLine());

             roomService.CreateRoom(roomNumber, categoryid);
        }

          public void ViewRoomsMenuu()
        {

            roomService.GetRooms();
        }

        public void ViewBookingMenu()
        {
            bookingService.GetBookings();
        }

        

      
    }
}