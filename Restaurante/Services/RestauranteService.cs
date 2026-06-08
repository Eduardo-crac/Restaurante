using Restaurante.Models;
using System.Text.Json;

namespace Restaurante.Services
{
    public class RestauranteService
    {
        private readonly string ruta = "productos.json";

        public List<Producto2> Productos { get; set; } = [];

        public RestauranteService()
        {
            Cargar();
        }

        public void Guardar()
        {
            var opciones = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(Productos, opciones);

            File.WriteAllText(ruta, json);
        }

        public void Cargar()
        {
            if (!File.Exists(ruta))
            {
                Productos = [];
                return;
            }

            string json = File.ReadAllText(ruta);

            Productos =
                JsonSerializer.Deserialize<List<Producto2>>(json)
                ?? [];
        }
    }
}
