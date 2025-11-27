using System.ComponentModel.DataAnnotations;

namespace DemostraciónAPI.DTOs
{
    public class CategoriaDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;
    }
}
