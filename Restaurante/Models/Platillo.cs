namespace Restaurante.Models
{
    public class Platillo : Producto
    {
        public string TipoCarne { get; set; } = "";
        public string Guarnicion { get; set; } = "";
    }
}
