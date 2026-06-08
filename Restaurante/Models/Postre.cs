namespace Restaurante.Models
{
    public class Postre : Producto
    {
        public bool Azucar { get; set; }
        public string Porcion { get; set; } = "";
    }
}
