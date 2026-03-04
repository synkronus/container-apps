using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PoliMarket.Models.Entities;

namespace PoliMarket.Components.Infrastructure.Data;

public class DatabaseSeeder
{
    private readonly PoliMarketDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(PoliMarketDbContext context, ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            if (await _context.Productos.AnyAsync(p => p.Id == "P001"))
            {
                _logger.LogInformation("Products already seeded. Skipping.");
                return;
            }

            var products = new List<Producto>
            {
                new Producto { Id = "P001", Nombre = "Arroz Diana Premium 500g", Descripcion = "Arroz blanco de alta calidad, grano largo", Precio = 3500, Categoria = "Alimentos Básicos", Stock = 150, StockMinimo = 20, StockMaximo = 500, UnidadMedida = "Paquete", Estado = true },
                new Producto { Id = "P002", Nombre = "Aceite Girasol 1L", Descripcion = "Aceite de girasol refinado para cocina", Precio = 8900, Categoria = "Alimentos Básicos", Stock = 80, StockMinimo = 15, StockMaximo = 200, UnidadMedida = "Botella", Estado = true },
                new Producto { Id = "P003", Nombre = "Leche Entera Alpina 1L", Descripcion = "Leche entera pasteurizada", Precio = 4200, Categoria = "Lácteos", Stock = 120, StockMinimo = 25, StockMaximo = 300, UnidadMedida = "Tetrapack", Estado = true },
                new Producto { Id = "P004", Nombre = "Pan Tajado Bimbo 450g", Descripcion = "Pan de molde tajado integral", Precio = 5600, Categoria = "Panadería", Stock = 60, StockMinimo = 10, StockMaximo = 150, UnidadMedida = "Paquete", Estado = true },
                new Producto { Id = "P005", Nombre = "Coca Cola 2L", Descripcion = "Bebida gaseosa sabor cola", Precio = 6800, Categoria = "Bebidas", Stock = 200, StockMinimo = 30, StockMaximo = 400, UnidadMedida = "Botella", Estado = true },
                new Producto { Id = "P006", Nombre = "Detergente Ariel 1kg", Descripcion = "Detergente en polvo para ropa", Precio = 12500, Categoria = "Limpieza", Stock = 90, StockMinimo = 15, StockMaximo = 200, UnidadMedida = "Caja", Estado = true },
                new Producto { Id = "P007", Nombre = "Jabón Rey 300g", Descripcion = "Jabón de tocador antibacterial", Precio = 2800, Categoria = "Aseo Personal", Stock = 180, StockMinimo = 25, StockMaximo = 350, UnidadMedida = "Barra", Estado = true },
                new Producto { Id = "P008", Nombre = "Papel Higiénico Scott 4 rollos", Descripcion = "Papel higiénico doble hoja", Precio = 8900, Categoria = "Aseo Personal", Stock = 75, StockMinimo = 12, StockMaximo = 180, UnidadMedida = "Paquete", Estado = true },
                new Producto { Id = "P009", Nombre = "Café Sello Rojo 500g", Descripcion = "Café molido tostado tradicional", Precio = 15200, Categoria = "Bebidas", Stock = 95, StockMinimo = 20, StockMaximo = 250, UnidadMedida = "Paquete", Estado = true },
                new Producto { Id = "P010", Nombre = "Azúcar Manuelita 1kg", Descripcion = "Azúcar blanca refinada", Precio = 4100, Categoria = "Alimentos Básicos", Stock = 110, StockMinimo = 18, StockMaximo = 300, UnidadMedida = "Bolsa", Estado = true },
                new Producto { Id = "P011", Nombre = "Pasta Doria Spaghetti 500g", Descripcion = "Pasta tipo spaghetti", Precio = 3800, Categoria = "Alimentos Básicos", Stock = 130, StockMinimo = 22, StockMaximo = 350, UnidadMedida = "Paquete", Estado = true },
                new Producto { Id = "P012", Nombre = "Yogurt Alpina 1L", Descripcion = "Yogurt natural sin azúcar", Precio = 6500, Categoria = "Lácteos", Stock = 55, StockMinimo = 10, StockMaximo = 120, UnidadMedida = "Botella", Estado = true },
                new Producto { Id = "P013", Nombre = "Atún Van Camps 160g", Descripcion = "Atún en aceite enlatado", Precio = 5900, Categoria = "Enlatados", Stock = 140, StockMinimo = 20, StockMaximo = 400, UnidadMedida = "Lata", Estado = true },
                new Producto { Id = "P014", Nombre = "Shampoo Head & Shoulders 375ml", Descripcion = "Shampoo anticaspa", Precio = 18500, Categoria = "Aseo Personal", Stock = 45, StockMinimo = 8, StockMaximo = 100, UnidadMedida = "Botella", Estado = true },
                new Producto { Id = "P015", Nombre = "Cepillo Dental Colgate", Descripcion = "Cepillo dental medio", Precio = 7200, Categoria = "Aseo Personal", Stock = 65, StockMinimo = 12, StockMaximo = 150, UnidadMedida = "Unidad", Estado = true }
            };

            await _context.Productos.AddRangeAsync(products);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Seeded {Count} products", products.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding products");
        }
    }
}
