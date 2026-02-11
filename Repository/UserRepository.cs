using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HApp.Context;
using HApp.Model;

namespace HApp.Repository
{
    public class UserRepository
    {
        public bool IsExist(string email)
        {
            foreach (User item in HAppContext.Users)
            {
                if(item.Email == email)
                {
                    return true;
                }
            }
            return false;
        }
        public void AddUser(User user)
        {
            HAppContext.Users.Add(user);
        }
        public User? GetUser(string email)
        {
            foreach(User item in HAppContext.Users)
            {
                if(item.Email == email)
                {
                    return item;
                }          
            }
            return null;
        }
        public List<User> GetUsers()
        {
            return HAppContext.Users;
        }
        
        public void DeleteUser(User user)
        {
            HAppContext.Users.Remove(user);
        }
    }
    
}