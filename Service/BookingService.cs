using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HApp.Context;
using HApp.Model;
using HApp.Repository;

namespace HApp.Service
{
    public class BookingService
    {
        BookingRepository bookingRepository = new BookingRepository();
        public Booking? CreateBooking(int customerId, int roomId)
        {
            Booking booking = new Booking()
            {
                Id = HAppContext.Bookings.Count + 1,
                CustomerId = customerId,
                RoomId = roomId
            };
          bookingRepository.AddBooking(booking);
          return booking;
        }

        public List<Booking> GetBookings()
        {
            var bookings = bookingRepository.GetBookings();
            return bookings;
        }

    
    }
    
}