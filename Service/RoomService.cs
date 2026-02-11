using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HApp.Context;
using HApp.Model;
using HApp.Repository;

namespace HApp.Service
{
    public class RoomService
    {
        RoomRepository roomRepository = new RoomRepository();
        public Room? CreateRoom(int number , int categoryId)
        {
            Room room = new Room()
            {
                Id = HAppContext.Rooms.Count + 1,
                 Number = number,
                 CategoryId = categoryId
            };
        
            roomRepository.AddRoom(room);
            return room;
        }

        public List<Room> GetRooms()
        {
            var rooms = roomRepository.GetRooms();
            return rooms;
        }




        
    }
}