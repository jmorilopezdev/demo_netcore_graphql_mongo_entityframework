using AutoMapper;
using DemoGraphQLEFMongoDB.Application.Commands;
using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Application.Inputs;
using DemoGraphQLEFMongoDB.Domain.Entities;

namespace DemoGraphQLEFMongoDB.Application.MappingProfiles
{

    public class ProductoProfile : Profile
    {
        public ProductoProfile()
        {
            CreateMap<Producto, ProductoDto>();
            CreateMap<CrearProductoInput, CrearProductoCommand>();
            CreateMap<EditarProductoInput, EditarProductoCommand>();
        }
    }
}
