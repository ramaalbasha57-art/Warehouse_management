using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using warehousApp.Core.Exceptions;
using warehousApp.Domain.Models;
using warehousApp.Infrastructure.Repostories;

namespace warehousApp.Application.Services
{
    public class AuthServices
    {
        private readonly IRepostory<User> _userRepostory; 
        public AuthServices(IRepostory<User> userRepostory) {
                _userRepostory = userRepostory;        
        }

        public User Login(string username, string password)
        {
            var users = _userRepostory.GetAll();
            var user = users.FirstOrDefault(u => u.Username == username && u.Password == password );
            if (user == null) 
            {
                throw new InvalidLoginException("INCORRECT USERNAME OR PASSWORD ");
            }
            return user;

        }


    }
}
