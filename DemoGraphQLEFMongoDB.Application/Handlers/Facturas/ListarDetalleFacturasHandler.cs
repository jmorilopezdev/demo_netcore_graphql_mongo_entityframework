using AutoMapper;
using DemoGraphQLEFMongoDB.Application.Queries;
using DemoGraphQLEFMongoDB.Domain.Entities;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using MediatR;
using System.Linq.Expressions;

namespace DemoGraphQLEFMongoDB.Application.Handlers.Facturas
{
    public class ListarDetalleFacturasHandler(IRepository<DetalleFactura> repository) : IRequestHandler<ListarDetalleFacturasQuery, IQueryable<DetalleFactura>>
    {
        private readonly IRepository<DetalleFactura> _repository = repository;

        public Task<IQueryable<DetalleFactura>> Handle(ListarDetalleFacturasQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<DetalleFactura, bool>> facturaIdPredicate = f => f.FacturaId == request.FacturaId;

            var facturasDetalleQueryable = _repository.GetAllAsQueryable().Where(facturaIdPredicate);

            return Task.FromResult(facturasDetalleQueryable);
        }
    }
}
