using Microsoft.EntityFrameworkCore;
using Pizzas.Api.Entities;

namespace Pizzas.Api
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Menu> Menus { get; set; }
        public DbSet<Producto> Productos { get; set; }
    }
}
