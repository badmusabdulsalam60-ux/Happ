using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HApp.Model;

namespace HApp.Context
{
    public class HAppContext
    {
        public static List<Booking> Bookings {get;set;} = new(); 
        public static List<Customer> Customers {get;set;} = new(); 
        public static List<Category> Categories {get;set;} = [
            new Category
            {
                Id = 1,
                Name = "Exclusive",
                Description = "luxury apartments",
                Price = 100000
            },
            new Category
            {
                Id = 2,
                Name = "Executive",
                Description = "calm apartments",
                Price = 75000
            }
        ]; 
        public static List<Room> Rooms {get;set;} = new(); 
        public static List<User> Users{get;set;} = [
            new User
            {
                Id = 1,
                Email = "admin@gmail.com",
                PassWord = "admin",
                Role = "super_admin"
            }
        ]; 
    }
}