using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HApp.Model
{
    public class Booking
    {
        public int Id {get;set;} 
        public int CustomerId {get;set;}
        public int RoomId {get;set;}
        public string ReferenceNumber {get;set;} = default!;
    }
}