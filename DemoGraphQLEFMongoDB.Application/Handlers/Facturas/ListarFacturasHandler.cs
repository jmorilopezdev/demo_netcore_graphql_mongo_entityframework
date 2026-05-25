using AutoMapper;
using DemoGraphQLEFMongoDB.Application.Queries;
using DemoGraphQLEFMongoDB.Domain.Entities;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Handlers.Facturas
{
    public class ListarFacturasHandler(IRepository<Factura> repository) : IRequestHandler<ListarFacturasQuery, IQueryable<Factura>>
    {
        private readonly IRepository<Factura> _repository = repository;

        public Task<IQueryable<Factura>> Handle(ListarFacturasQuery request, CancellationToken cancellationToken)
        {
            var facturasQueryable = _repository.GetAllAsQueryable();

            return Task.FromResult(facturasQueryable);
        }
    }
}
