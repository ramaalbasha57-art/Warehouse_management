using System;
using warehousApp.Domain.Enums;
using warehousApp.Domain.Models;
using warehousApp.Infrastructure.Repostories;

namespace warehousApp.Application.Services
{
    public class UserService
    {
        private readonly IRepostory<User> _repo;

        public UserService(IRepostory<User> repo)
        {
            _repo = repo;
        }

        // View users
        public List<User> GetAll()
        {
            return _repo.GetAll();
        }

        // Add user
        public void Add(string username, string password, UserRole role)
        {
            var users = _repo.GetAll();

            var newUser = new User
            {
                Id = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1,
                Username = username,
                Password = password,
                Role = role
            };

            users.Add(newUser);
            _repo.SaveAll(users);
        }

        // Update user
        public void Update(int id, string username, string password, UserRole role)
        {
            var users = _repo.GetAll();
            var user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return;

            user.Username = username;
            user.Password = password;
            user.Role = role;

            _repo.SaveAll(users);
        }

        // Delete user
        public void Delete(int id)
        {
            var users = _repo.GetAll();
            var user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return;

            users.Remove(user);
            _repo.SaveAll(users);
        }
    }
}
