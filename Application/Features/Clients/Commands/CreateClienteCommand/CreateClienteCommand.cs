using Application.Wrappers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Clients.Commands.CreateClienteCommand
{
    //Se requiere Implementar el patron mediador (MediatR)
    //Este sirve, cuando se ejecuta el llamado de algo, hay un ente en medio que permite redirigir la implementacion de ese object
    public class CreateClienteCommand : IRequest<Response<int>>  //Response no existia, se creo en Wrappers. 
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public DateTime FechaDeNacimiento { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string? Direccion { get; set; }
    }

    //se requiere para crear una clase implementadora

    //Vamos a recibir de la WebApi el objeto tipo comando
    public class CreateClienteCommandHandler : IRequestHandler<CreateClienteCommand, Response<int>>
    {
        //Cuando se llame por el controlador va a ejecutar esta clase mediadora/manejador
        public async Task<Response<int>> Handle(CreateClienteCommand request, CancellationToken cancellationToken)
        {
            //Se requiere guardar en un repositorio de datos, requeriremos una persistencia
            throw new NotImplementedException();
        }
    }
}
