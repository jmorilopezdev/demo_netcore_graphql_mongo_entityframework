namespace DemoGraphQLEFMongoDB.Application.Dtos
{    
    public record CategoriaDto
    {
        public Guid Id { get; init; }
        public string Nombre { get; init; } = string.Empty;
        public string Descripcion { get; init; } = string.Empty;
    }
}
