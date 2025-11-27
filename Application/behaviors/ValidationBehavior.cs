using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.behaviors
{
    //Clase para canalizar todas las peticiones realizadas
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        //Pasamos un tipo IValidator del Nugget Fluent.Validation
        private readonly IEnumerable<IValidator<TRequest>> _validator;
        //MediaTR implementa el Patron Mediador y con el Fluent nos permitira validar todo el contenido y canalizarlo antes de que entre al HTTP

        //Constructor
        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validator)
        {
            _validator = validator;
        }

        //Metodo Handle se requiere crear global para canalizar todas las peticiones
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            //Condicional buscando si hay algun validator
            if (_validator.Any())
            {
                //El canalizador intercepta y recepta la peticion entrante
                var context = new FluentValidation.ValidationContext<TRequest>(request);
                //Obtenemos los resultados de las validaciones y de forma asincronica hacemos un validate Async
                var  validationResults = await Task.WhenAll(_validator.Select(v => v.ValidateAsync(context, cancellationToken)));
                //Ahora con failures, recolectamos los errores que no cumplan con las reglas de negocio. Los devuelve y lo enlista
                var failures = validationResults.SelectMany(r => r.Errors).Where(f => f != null).ToList();


                //Si no cumple con ningun campo requeridos, sera capturado
                if (failures.Count != 0)
                    throw new Exceptions.ValidationException(failures); //Lanzamos esta excepcion detallada en ValidationException
            }
            return await next();
        }
    }
}
