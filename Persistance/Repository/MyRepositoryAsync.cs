using Application.Interface;
using Ardalis.Specification.EntityFrameworkCore;
using Persistance.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.Repository
{
    //Clase publica que recibe un Tipo que hereda de la clase RepositoryBase (Tiene la implementacion para las clases del EntityFramework del dbcontext
    //Luego le pasamos la Interfaz creada y la T viene del dominio del BaseEntity que dice que T sera una clase, asi se especifica
    public class MyRepositoryAsync<T> : RepositoryBase<T>, IRepositoryAsync<T> where T : class
    {
        //Se alimenta de un _dbContext
        private readonly ApplicationDbContext _dbContext;

        //Constructor
        public MyRepositoryAsync(ApplicationDbContext dbContext) :base(dbContext) //Base
        {
            this._dbContext = dbContext;
        }
    }
}
