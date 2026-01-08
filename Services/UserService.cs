using Adavanced_programming_project.Exceptions;
using Adavanced_programming_project.Helpers;
using Adavanced_programming_project.Interfaces;
using Adavanced_programming_project.Models;
using Adavanced_programming_project.Models.@enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Services
{
    internal class UserService
    {
        private readonly IRepository<User> _userRepo;
        public UserService(IRepository<User> userRepo)
        {
            _userRepo = userRepo;
        }
        public List<User> GetAll()
        {
            return _userRepo.GetAll();
        }
        public User GetById(Guid id)
        {
            return _userRepo.GetById(id);
        }
        public User Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new Exception("Username and password are required");
            }

            var hashPass = HashHelper.HashPassword(password);
            var user = _userRepo.GetAll().FirstOrDefault(u =>
                u.UserName == username &&
                u.HashPassword == hashPass);

            if (user == null)
                throw new InvalidLoginException();

            return user;
        }
        public void AddCashier(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new Exception("Username is required");

            ValidationHelper.ValidatePassword(password);

            if (_userRepo.GetAll().Any(u => u.UserName == username))
            {
                throw new Exception("User Already Exists");
            }
            var cashier = new User(username, password, UserRole.Cashier);
            _userRepo.Add(cashier);
        }
        public void UpdateCashier(Guid id, string newUsername, string newPassword)
        {
            if (String.IsNullOrWhiteSpace(newUsername))
            {
                throw new Exception("Username is required");
            }
            var users = _userRepo.GetAll();
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            if (user.Role == UserRole.Manager)
            {
                throw new Exception("Manager cannot be updated");
            }
            if (users.Any(u => u.Id != id && u.UserName == newUsername))
            {
                throw new Exception("Username already exists");
            }
            user.UserName = newUsername;
            // if
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                ValidationHelper.ValidatePassword(newPassword);
                user.SetPassword(newPassword);
            }

            _userRepo.Update(user);
        }
        public void DeleteCashier(Guid id)
        {
            //get user to check conditions
            var user = _userRepo.GetById(id);
            if (user == null)
                throw new Exception("User not found.");
            if (user.Role == UserRole.Manager)
                throw new Exception("Cannot delete manager");

            _userRepo.Delete(id);
        }
        /*
         * Method for (seed)
         * Add defult manager for one time
         */
        public void AddManager(User Manager)
        {
            if (_userRepo.GetAll().Any(u => u.Role == UserRole.Manager))
                throw new Exception("Manager Already Exists");

            _userRepo.Add(Manager);
        }
    }
}
