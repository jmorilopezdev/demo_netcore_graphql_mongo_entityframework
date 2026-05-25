namespace DemoGraphQLEFMongoDB.Application.Dtos
{
    public record ProductoDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }

        public Guid CategoriaId { get; set; }
    }
}
