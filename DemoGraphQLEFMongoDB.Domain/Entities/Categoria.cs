using System.ComponentModel.DataAnnotations;

namespace DemoGraphQLEFMongoDB.Domain.Entities;

public class Categoria
{
    [Key]
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; } = string.Empty;

    // Relación 1 a N
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
