using DemoGraphQLEFMongoDB.Application.Commands;
using DemoGraphQLEFMongoDB.Domain.Entities;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Handlers.Productos
{
    public class EliminarProductoHandler(IRepository<Producto> repository) : IRequestHandler<EliminarProductoCommand, bool>
    {
        private readonly IRepository<Producto> _repository = repository;

        public async Task<bool> Handle(EliminarProductoCommand request, CancellationToken cancellationToken)
        {
            var categoria = await _repository.GetByIdAsync(request.Id);
            if (categoria == null) return false;

            await _repository.DeleteAsync(categoria);
            return true;
        }
    }
}
