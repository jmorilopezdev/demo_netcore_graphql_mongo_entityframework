using AutoMapper;
using DemoGraphQLEFMongoDB.Application.Commands;
using DemoGraphQLEFMongoDB.Application.Dtos;
using DemoGraphQLEFMongoDB.Domain.Entities;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Handlers.Categorias
{
    public class EditarCategoriaHandler(IRepository<Categoria> repository, IMapper mapper) : IRequestHandler<EditarCategoriaCommand, CategoriaDto>
    {
        private readonly IRepository<Categoria> _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<CategoriaDto> Handle(EditarCategoriaCommand request, CancellationToken cancellationToken)
        {
            var categoria = await _repository.GetByIdAsync(request.Id);

            if (categoria == null) throw new Exception("Categoria no encontrada");

            if (!string.IsNullOrEmpty(request.Nombre)) categoria.Nombre = request.Nombre;
            if (!string.IsNullOrEmpty(request.Descripcion)) categoria.Descripcion = request.Descripcion;

            await _repository.UpdateAsync(categoria);

            return  _mapper.Map<CategoriaDto>(categoria);
        }
    }
}
