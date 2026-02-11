using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HApp.Menu
{
    public partial class MainMenu
    {
        public void CustomerStart()
        {
            Console.WriteLine("1. View Rooms\n2. Make Bookings\n3. Fund Wallet\n4. Check Wallet Balance\n#. Logout");
            string input = Console.ReadLine();

            if(input == "1")
            {
                ViewRoomsMenu();
                CustomerStart();
            }
            else if(input == "2")
            {
                CreateBookingMenu();
                AdminStart();

            }
            else if(input == "3")
            {
                FundWalletMenu();
                CustomerStart();
            }
            else if(input == "4")
            {
                CheckBalanceMenu();
                CustomerStart();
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

        public void CheckBalanceMenu()
        {
            Console.Write("Enter your email: ");
            string email = Console.ReadLine();

            var response = customerService.CheckBalance(email);
            Console.WriteLine($"wallet balance is {response}");

            
        }

        public void FundWalletMenu()
        {
            Console.Write("Enter your email: ");
            string email = Console.ReadLine();
            Console.Write("Enter amount: ");
            decimal amount = decimal.Parse(Console.ReadLine());

            var input = customerService.FundWallet(email, amount);
            Console.WriteLine($"You have Fund your Wallet with {input}");

        }

        public void ViewRoomsMenu()
        {

            roomService.GetRooms();
        }

        public void CreateBookingMenu()
        {
            Console.WriteLine("Enter the Roomid");
            int roomId = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the Categoryid");
            int customerId = int.Parse(Console.ReadLine());
            bookingService.CreateBooking(roomId, customerId);

        }
        

        
    }
}