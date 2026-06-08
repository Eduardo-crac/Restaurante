namespace Restaurante.Models
{
    public class Producto2
    {
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public decimal PrecioBase { get; set; }

        public string TipoProducto { get; set; } = "";

        public int Vol { get; set; }
        public string TipoBebida { get; set; } = "";

        public string TipoCarne { get; set; } = "";
        public string Guarnicion { get; set; } = "";

        public bool Azucar { get; set; }
        public string Porcion { get; set; } = "";
    }
}
