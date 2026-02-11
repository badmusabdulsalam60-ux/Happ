using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HApp.Context;
using HApp.Model;

namespace HApp.Repository
{
    public class BookingRepository
    {
        public void AddBooking(Booking booking)
        {
            HAppContext.Bookings.Add(booking);
        }
        public Booking? GetBooking(int id)
        {
            foreach(Booking item in HAppContext.Bookings)
            {
                if(item.Id == id)
                {
                    return item;
                }          
            }
            return null;
        }
        public List<Booking> GetBookings()
        {
            return HAppContext.Bookings;
        }
        
        public void DeleteBooking(Booking booking)
        {
            HAppContext.Bookings.Remove(booking);
        }
    }
    
}