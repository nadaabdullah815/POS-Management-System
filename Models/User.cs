using Adavanced_programming_project.Helpers;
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
        public Guid Id { get; }= Guid.NewGuid();
        public string Name { get; set; }
        public string Email { get; set; }
        public string HashPassword { get; set; }
        public UserRole Role { get; private set; }
        public User() { }
        public void SetPassword(string password)
        {
            HashPassword = HashHelper.ComputeSha256(password);
        }

    }
}
