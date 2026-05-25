using System.ComponentModel.DataAnnotations;

namespace DemoGraphQLEFMongoDB.Domain.Entities
{
    public class Factura
    {
        [Key]
        public Guid Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Cliente { get; set; } = string.Empty;

        public ICollection<DetalleFactura> Detalles { get; set; } = new List<DetalleFactura>();
    }
}
