using System.ComponentModel.DataAnnotations;

namespace DemoGraphQLEFMongoDB.Domain.Entities
{
    public class Usuario
    {
        [Key]
        public Guid Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
    }
}
