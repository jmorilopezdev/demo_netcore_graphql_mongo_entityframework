using DemoGraphQLEFMongoDB.Application.Commands;
using DemoGraphQLEFMongoDB.Domain.Entities;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Handlers.Categorias
{
    public class EliminarCategoriaHandler(IRepository<Categoria> repository) : IRequestHandler<EliminarCategoriaCommand, bool>
    {
        private readonly IRepository<Categoria> _repository = repository;

        public async Task<bool> Handle(EliminarCategoriaCommand request, CancellationToken cancellationToken)
        {
            var categoria = await _repository.GetByIdAsync(request.Id);
            if (categoria == null) return false;

            await _repository.DeleteAsync(categoria);
            return true;
        }
    }
}
