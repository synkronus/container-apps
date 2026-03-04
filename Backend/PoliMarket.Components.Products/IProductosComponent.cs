using PoliMarket.Models.Entities;
using PoliMarket.Models.Common;

namespace PoliMarket.Components.Products;

public interface IProductosComponent
{
    Task<ApiResponse<Producto>> CreateProductAsync(Producto producto);
    Task<ApiResponse<Producto>> GetProductByIdAsync(string productoId);
    Task<ApiResponse<Producto>> UpdateProductAsync(string productoId, Producto producto);
    Task<ApiResponse<bool>> DeleteProductAsync(string productoId);
    Task<ApiResponse<ProductListResponse>> GetProductsAsync(int page = 1, int pageSize = 10, string? categoria = null, bool? activo = null, string? searchTerm = null);
    Task<ApiResponse<List<string>>> GetCategoriesAsync();
    Task<ApiResponse<Producto>> UpdateProductPriceAsync(string productoId, double nuevoPrecio, string usuarioResponsable);
    Task<ApiResponse<List<Producto>>> GetLowStockProductsAsync();
}

public class ProductListResponse
{
    public List<Producto> Products { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

public class CreateProductRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public double Precio { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public int Stock { get; set; }
    public int StockMinimo { get; set; } = 10;
    public int StockMaximo { get; set; } = 1000;
    public string UnidadMedida { get; set; } = "Unidad";
}

public class UpdatePriceRequest
{
    public double NuevoPrecio { get; set; }
    public string UsuarioResponsable { get; set; } = string.Empty;
    public string? Motivo { get; set; }
}
