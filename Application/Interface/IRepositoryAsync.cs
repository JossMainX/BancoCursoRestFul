using Ardalis.Specification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    //Aplicando el patron repositorio
    public interface IRepositoryAsync<T> : IRepositoryBase<T> where T: class //RepositoryBase viene del Nugget de Ardalis
    {
    }
    public interface IReadRepositoryAsync<T> :IReadRepositoryBase<T> where T: class //IReadRepository y RepositoryBase trae todo lo que se requiere
    {
    }
}
