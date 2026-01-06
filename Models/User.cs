using Adavanced_programming_project.Helpers;
using Adavanced_programming_project.Models.@enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Models
{
    public class User
    {
        public Guid Id { get; private set; }
        public string UserName { get; set; }
        // password private set to make it cannot edit out of class
        public string HashPassword { get; private set; }
        public UserRole Role { get; private set; }
        public User() { }
        public User(string userName, string password, UserRole role)
        {
            Id = Guid.NewGuid();
            UserName = userName;
            SetPassword(password);
            Role = role;
        }
        public void SetPassword(string password)
        {
            HashPassword = HashHelper.HashPassword(password);
        }
    }
}
