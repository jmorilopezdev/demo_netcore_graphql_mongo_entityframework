namespace DemoGraphQLEFMongoDB.Application.Inputs
{
    #region Factura
    public record CrearDetalleInput(Guid ProductoId, int Cantidad, decimal Precio);

    #endregion  Factura

    #region Categoria

    public record CrearCategoriaInput(string Nombre, string Descripcion);
    public record EditarCategoriaInput(Guid Id, string? Nombre, string Descripcion);

    #endregion Categoria

    #region Producto
    
    public record CrearProductoInput(string Nombre, decimal Precio, Guid CategoriaId);
    public record EditarProductoInput(Guid Id, string? Nombre, decimal? Precio, Guid? CategoriaId);

    #endregion Producto
}
