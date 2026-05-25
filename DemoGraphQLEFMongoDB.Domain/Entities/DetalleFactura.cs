using System.ComponentModel.DataAnnotations;

namespace DemoGraphQLEFMongoDB.Domain.Entities
{
    public class DetalleFactura
    {
        [Key]
        public Guid Id { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        public Guid FacturaId { get; set; }
        public Factura? Factura { get; set; }

        public Guid ProductoId { get; set; }
        public Producto? Producto { get; set; }
    }
}
