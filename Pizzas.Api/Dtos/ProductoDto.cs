namespace Pizzas.Api.Dtos
{
    public class ProductoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Ingredientes { get; set; }
        public string Ruta { get; set; }
        public decimal Precio { get; set; }
    }
    // Hereda de ProductoDto para incluir información del menú al que pertenece el producto
    public class ProductoConMenuDto : ProductoDto
    {
        public MenuDto Menu { get; set; }
    }

    public class ProductoRequestDto
    {
        public string Nombre { get; set; }
        public string Ingredientes { get; set; }
        public string Ruta { get; set; }
        public decimal Precio { get; set; }
    }
}
