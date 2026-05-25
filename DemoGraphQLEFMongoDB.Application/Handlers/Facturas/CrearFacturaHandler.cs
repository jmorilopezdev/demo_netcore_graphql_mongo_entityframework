using DemoGraphQLEFMongoDB.Application.Commands;
using DemoGraphQLEFMongoDB.Domain.Entities;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Handlers.Facturas
{
    public class CrearFacturaHandler(IRepository<Factura> repository) : IRequestHandler<CrearFacturaCommand, Factura>
    {
        private readonly IRepository<Factura> _repository = repository;

        public async Task<Factura> Handle(CrearFacturaCommand request, CancellationToken cancellationToken)
        {
            return await _repository.AddAsync(request.Factura);
        }
    }
}
