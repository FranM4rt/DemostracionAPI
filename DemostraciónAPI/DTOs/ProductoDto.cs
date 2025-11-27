using System.ComponentModel.DataAnnotations;

namespace DemostraciónAPI.DTOs
{
    public class ProductoDto
    {
        public string Nombre { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        public int CategoriaId { get; set; }
    }
}
