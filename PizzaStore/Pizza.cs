using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace PizzaStore
{
    class Pizza
    {
        public int Number { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<string> Description { get; set; } = new();
        public int Pris { get; set; }

        public Dictionary<int, Pizza> Pizzas { get; private set; }

        public Pizza()
        {
            Pizzas = LoadFromFile();
        }


        public static Dictionary<int, Pizza> LoadFromFile()
        {
            
            var filePath = Path.Combine(AppContext.BaseDirectory, "pizzas.json");
            
            var json = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var pizzas = JsonSerializer.Deserialize<Dictionary<int, Pizza>>(json, options) ?? new Dictionary<int, Pizza>();

            return pizzas;
        }
    }
}
