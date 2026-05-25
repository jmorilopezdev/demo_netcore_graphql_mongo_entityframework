using System.ComponentModel.DataAnnotations;

namespace DemoGraphQLEFMongoDB.Domain.Entities
{
    public class Producto
    {
        [Key]
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }

        public Guid CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
    }
}
