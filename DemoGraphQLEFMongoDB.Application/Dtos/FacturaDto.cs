namespace DemoGraphQLEFMongoDB.Application.Dtos
{
    public record FacturaDto
    {
        public Guid Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Cliente { get; set; } = string.Empty;

        public ICollection<DetalleFacturaDto>? Detalles { get; set; }
    }
}
