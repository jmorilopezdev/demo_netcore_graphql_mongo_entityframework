using AutoMapper;
using DemoGraphQLEFMongoDB.Application.Commands;
using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Domain.Entities;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Handlers.Categorias
{
    public class CrearCategoriaHandler(IRepository<Categoria> repository, IMapper mapper) : IRequestHandler<CrearCategoriaCommand, CategoriaDto>
    {
        private readonly IRepository<Categoria> _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<CategoriaDto> Handle(CrearCategoriaCommand request, CancellationToken cancellationToken)
        {
            var categoria = new Categoria
            {
                Id = Guid.NewGuid(),
                Nombre = request.Nombre,
                Descripcion = request.Descripcion
            };

            var categoriaAdded = await _repository.AddAsync(categoria);
            
            return _mapper.Map<CategoriaDto>(categoriaAdded);
        }
    }
}
