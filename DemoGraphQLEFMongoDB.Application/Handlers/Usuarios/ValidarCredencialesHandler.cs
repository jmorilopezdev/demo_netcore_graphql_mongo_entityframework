using DemoGraphQLEFMongoDB.Application.Queries;
using DemoGraphQLEFMongoDB.Domain.Entities;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using MediatR;

namespace DemoGraphQLEFMongoDB.Application.Handlers.Usuarios
{
    public class ValidarCredencialesHandler(IRepository<Usuario> repository) : IRequestHandler<ValidarCredencialesQuery, Usuario?>
    {
        private readonly IRepository<Usuario> _repository = repository;

        public Task<Usuario?> Handle(ValidarCredencialesQuery request, CancellationToken cancellationToken)
        {
            var usuarioEncontrado = _repository.GetAllAsQueryable().Where(x=> x.Login == request.Email).FirstOrDefault();

            if (usuarioEncontrado != null)
            {
                if (usuarioEncontrado.Contrasena == request.Password)
                {
                    return Task.FromResult<Usuario?>(usuarioEncontrado);
                }
            }

            return Task.FromResult<Usuario?>(null);
        }
    }
}
