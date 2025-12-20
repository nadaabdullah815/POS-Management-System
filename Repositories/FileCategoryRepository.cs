using Adavanced_programming_project.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Repositories
{
    public class FileCategoryRepository : IRepository<Category>
    {
        private readonly string _filePath;
        //ReadMe : FileRepositories 1
        public FileCategoryRepository()
        {
            _filePath = Path.Combine("Data", "categories.json");
            if (!Directory.Exists("Data"))
            {
                Directory.CreateDirectory("Data");
            }
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }
        public void Add(Category item)
        {
            var categories = GetAll();
            categories.Add(item);
            SaveAll(categories);
        }
        public void Delete(Guid id)
        {
            var categories = GetAll();
            //ReadMe : FileRepositories : Delete Method
            categories.RemoveAll(c => c.Id == id);
            SaveAll(categories);
        }
        public void Update(Category item)
        {
            var categories = GetAll();
            var index = categories.FindIndex(c => c.Id == item.Id);
            if (index != -1)
            {
                categories[index] = item;
                SaveAll(categories);
            }
        }
        public Category GetById(Guid id)
        {
            var categories = GetAll();
            foreach (var c in categories)
            {
                if (c.Id == id)
                {
                    return c;
                }
            }
            return null;
        }
        public List<Category> GetAll()
        {
            using var reader = new StreamReader(_filePath);
            var json = reader.ReadToEnd();
            // ReadMe : FileRepositories : GetAll Method 1
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Category>();
            }
            // ReadMe : FileRepositories : GetAll Method 2
            return JsonSerializer.Deserialize<List<Category>>(json) ?? new List<Category>();
        }
        public void SaveAll(List<Category> categories) 
        {
            using var writer = new StreamWriter(_filePath);
            var json = JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
            writer.Write(json);
        }
    }
}
