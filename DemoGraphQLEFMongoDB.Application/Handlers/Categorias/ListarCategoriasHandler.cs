using AutoMapper;
using AutoMapper.QueryableExtensions;
using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Application.Queries;
using DemoGraphQLEFMongoDB.Domain.Entities;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Handlers.Categorias
{
    public class ListarCategoriasHandler(IRepository<Categoria> repository, IMapper mapper) : IRequestHandler<ListarCategoriasQuery, IQueryable<CategoriaDto>>
    {
        private readonly IRepository<Categoria> _repository = repository;
        private readonly IMapper _mapper = mapper;

        public Task<IQueryable<CategoriaDto>> Handle(ListarCategoriasQuery request, CancellationToken cancellationToken)
        {
            var categoriasQueryable = _repository.GetAllAsQueryable().ProjectTo<CategoriaDto>(_mapper.ConfigurationProvider);

            return Task.FromResult(categoriasQueryable);
        }
    }
}
