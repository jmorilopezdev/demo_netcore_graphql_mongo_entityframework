using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Commands
{
    public class EliminarCommand {}
    public record EliminarCategoriaCommand(Guid Id) : IRequest<bool>;
    public record EliminarProductoCommand(Guid Id) : IRequest<bool>;
}
