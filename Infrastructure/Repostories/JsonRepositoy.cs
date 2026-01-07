using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using warehousApp.Infrastructure.Repostories;

namespace warehousApp.Infrastructure.Repostories
{
    public class JsonRepositoy<T> : IRepostory<T>
    {
        private readonly string _filePath;

        public JsonRepositoy(string filePath) {
            _filePath = filePath;
        }
        public void SaveAll(List<T> items)
        {
            var directory = Path.GetDirectoryName(_filePath);
        
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions
            {
                WriteIndented = true,
            });
            File.WriteAllText(_filePath, json);
        }
        public List<T> GetAll()
        {
            if (!File.Exists(_filePath))
                return new List<T>();
            var json = File.ReadAllText(_filePath);
            if (string.IsNullOrEmpty(json))
                return new List<T>();
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
    }
}
