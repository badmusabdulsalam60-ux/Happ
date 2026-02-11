using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HApp.Context;
using HApp.Model;

namespace HApp.Repository
{
    public class RoomRepository
    {
        public void AddRoom(Room room)
        {
            HAppContext.Rooms.Add(room);
        }
        public Room? GetRoom(int id)
        {
            foreach(Room item in HAppContext.Rooms)
            {
                if(item.Id == id)
                {
                    return item;
                }          
            }
            return null;
        }
        public List<Room> GetRooms()
        {
            return HAppContext.Rooms;
        }
        
        public void DeleteRoom(Room room)
        {
            HAppContext.Rooms.Remove(room);
        }
    }
    
}