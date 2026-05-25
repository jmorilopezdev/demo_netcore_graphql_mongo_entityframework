using AutoMapper;
using DemoGraphQLEFMongoDB.Application.Commands;
using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Application.Inputs;
using DemoGraphQLEFMongoDB.Domain.Entities;


namespace DemoGraphQLEFMongoDB.Application.MappingProfiles
{
    public class CategoriaProfile : Profile
    {
        public CategoriaProfile()
        {
            CreateMap<Categoria, CategoriaDto>();
            CreateMap<CrearCategoriaInput, CrearCategoriaCommand>();
            CreateMap<EditarCategoriaInput, EditarCategoriaCommand>();
        }
    }
}
