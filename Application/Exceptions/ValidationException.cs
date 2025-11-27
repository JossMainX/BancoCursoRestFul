using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Exceptions
{
    internal class ValidationException : Exception
    {
        public List<string> Errors { get; }

        //Va a estar arrojando por el constructor cada vez que de errores de validacion
        public ValidationException() :base ("se han producido uno o mas errores de validacion")
        {
            Errors = new List<string>();
        }
        // esos errores seran recopilados como un un listado nuevo y se le pone get para que burbejen los errores, a travez del Fluent.Validation

        //Hacemos otro constructor para que recolecte con el IEnumerable, las ennumeraciones de las validaciones
        public ValidationException(IEnumerable<ValidationFailure> failures) : this()
        {
            //Foreach para recorrer los errores receptados
            foreach (var failure in failures)
            {
                Errors.Add(failure.ErrorMessage);
            }
        }
    }
}
