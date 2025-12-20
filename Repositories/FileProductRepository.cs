using Adavanced_programming_project.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Repositories
{
    internal class FileProductRepository : IRepository<Product>
    {
        private readonly string _filePath;
        //ReadMe : FileRepositories 1
        public FileProductRepository()
        {
            _filePath = Path.Combine("Data", "products.json");

            if (!Directory.Exists("Data"))
            {
                Directory.CreateDirectory("Data");
            }
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }
        public List<Product> GetAll()
        {
            using var reader = new StreamReader(_filePath);
            var json = reader.ReadToEnd();
            // ReadMe : FileRepositories : GetAll Method 1
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Product>();
            }
            // ReadMe : FileRepositories : GetAll Method 2
            return JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
        }
        public void SaveAll(List<Product> products)
        {
            using var writer = new StreamWriter(_filePath);
            //البارامتر التاني منشان يكون ملف الجيسون منسق و قابل للقراءة في حال التشييك اليدوي عالملف
            var json = JsonSerializer.Serialize(products, new JsonSerializerOptions { WriteIndented = true});
            writer.Write(json);
        }
        public void Add(Product product)
        {
            var products = GetAll();
            products.Add(product);
            SaveAll(products);
        }
        public void Update(Product product)
        {
            var products = GetAll();
            var index = products.FindIndex(c => c.Id == product.Id);
            if (index != -1)
            {
                products[index] = product;
                SaveAll(products);
            }
        }
        public void Delete(Guid id)
        {
            var products = GetAll();
            /** 
             * we choice RemoveAll because it remove everything that matches the condition
             * and doesn't care about the number of items in the list
             * and it doesn't need index 
            **/
            products.RemoveAll(c => c.Id == id);
            SaveAll(products);
        }
        public Product GetById(Guid id)
        {
            var products = GetAll();
            foreach (var p in products)
            {
                if (p.Id == id)
                {
                    return p;
                }
            }
            return null;
        }
    }
}
