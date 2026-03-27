using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Pizzas.Api.Entities
{
    public class Producto
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;
        [StringLength(200)]
        public string Ingredientes { get; set; } = string.Empty;
        [Required]
        [StringLength(200)]
        public string Ruta { get; set; } = string.Empty;
        [Required]
        [Precision(18, 2)]
        public decimal Precio { get; set; }
        public int MenuId { get; set; }
        public Menu Menu { get; set; }

        public Producto()
        {
            
        }
    }
}
