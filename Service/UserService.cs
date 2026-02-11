using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HApp.Context;
using HApp.Model;
using HApp.Repository;

namespace HApp.Service
{
    public class UserService
    {
        UserRepository userRepository = new UserRepository();
        public User? Login(string email, string password)
        {
            var user = userRepository.GetUser(email);
            if(user == null)
            {
                return null;
            }
            if(user.PassWord != password)
            {
                return null;
            }
            return user;
        }
    }
}