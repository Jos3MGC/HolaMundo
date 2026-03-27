using System.ComponentModel.DataAnnotations;

namespace Pizzas.Api.Entities
{
    public class Menu
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Titulo { get; set; } = string.Empty;
        [StringLength(100)]
        public string Subtitulo { get; set; } = string.Empty;
        [Required]
        [StringLength(200)]
        public string Ruta { get; set; } = string.Empty;

        public List<Producto> Productos { get; set; } = new();
        public Menu()
        {
            
        }
    }
}
