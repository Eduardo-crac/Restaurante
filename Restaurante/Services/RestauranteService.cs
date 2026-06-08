using Restaurante.Models;
using System.Text.Json;

namespace Restaurante.Services
{
    public class RestauranteService
    {
        private readonly string ruta = "Datos/productos.json";

        public List<Producto> Productos { get; set; } = new();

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
                Productos = new();
                return;
            }

            string json = File.ReadAllText(ruta);

            Productos = JsonSerializer.Deserialize<List<Producto>>(json)
                        ?? new();
        }
    }
}
