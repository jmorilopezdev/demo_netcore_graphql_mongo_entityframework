namespace DemoGraphQLEFMongoDB.Application.Dtos
{
    public record DetalleFacturaDto
    {
        public Guid Id { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        public Guid FacturaId { get; set; }

        public Guid ProductoId { get; set; }
        public ProductoDto? Producto { get; set; }
    }
}
