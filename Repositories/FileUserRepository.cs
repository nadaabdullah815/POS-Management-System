using Adavanced_programming_project.Interfaces;
using Adavanced_programming_project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Repositories
{
    internal class FileUserRepository : IRepository<User>
    {
        private readonly string _filePath;
        public FileUserRepository()
        {
            _filePath = Path.Combine("Data", "users.json");

            if (!Directory.Exists("Data"))
            {
                Directory.CreateDirectory("Data");
            }
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }
        public List<User> GetAll()
        {
            using var reader = new StreamReader(_filePath);
            var json = reader.ReadToEnd();
            // ReadMe : FileRepositories : GetAll Method 1
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<User>();
            }
            // ReadMe : FileRepositories : GetAll Method 2
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }
        public void SaveAll(List<User> users)
        {
            using var writer = new StreamWriter(_filePath);
            var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            writer.Write(json);
        }
        public void Add(User user)
        {
            var users = GetAll();
            users.Add(user);
            SaveAll(users);
        }
        public void Delete(Guid id)
        {
            var users = GetAll();
            users.RemoveAll(u => u.Id == id);
            SaveAll(users);
        }
        public User? GetById(Guid id)
        {
            var users = GetAll();
            return users.Find(u => u.Id == id);
        }
        // Maybe not use it
        public User? GetByName(string name)
        {
            var users = GetAll();
            return users.Find(u => u.UserName == name);
        }
        /*
         * Updating users is not supported,
         * but we put the method because the class implements IRepository interface
         * therefore, all its methods are implemented
         * and we won't create a new interface.
         */
        public void Update(User user)
        {
            throw new NotSupportedException("Updating users is not supported.");
        }
    }
}
