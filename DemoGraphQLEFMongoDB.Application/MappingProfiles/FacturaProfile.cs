using AutoMapper;
using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Domain.Entities;

namespace DemoGraphQLEFMongoDB.Application.MappingProfiles
{
    public class FacturaProfile : Profile
    {
        public FacturaProfile()
        {
            CreateMap<Factura, FacturaDto>();
            CreateMap<DetalleFactura, DetalleFacturaDto>();
        }
    }
}
