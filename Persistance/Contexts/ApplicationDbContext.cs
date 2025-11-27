using Application.Interface;
using Domain.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.Contexts
{
    //Creamos una clase que manejara la persistencia de datos
    public class ApplicationDbContext : DbContext
    {
        private readonly IDateTimeService _dateTime; //Ya que hicimos una injeccion pues claramente su propiedad privada
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> context, IDateTimeService dateTime) : base(context)
        {
            //Esto se hace por que el comportamiento del QueryTrackingBahavior dice que mantendra una entidad o cualquier cambio, la mantendra en el change y tambien
            //Las arreglara
            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        }

        //Pero se require crear una interfaz llamada IDateTimeService
        //Esta interfaz ayudara que a travez del context pueda Injectar como una dependencia

        //Ponemos el DbSet
        public DbSet<Cliente> Clientes { get; set; }

        //Sobreescrivimos el metodo SaveChangesAsync, lo que hace es guardar todos los cambios de base de datos, luego de hacer nuestras transacciones
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            //
            foreach(var entry in ChangeTracker.Entries<AudiTableBaseEntity>())
            {
                switch (entry.State)
                {
                    //Para Obtener la fecha de creado y modificado por
                    case EntityState.Added:
                        entry.Entity.Created = _dateTime.NowUtc;
                        break;
                    case EntityState.Modified:
                        entry.Entity.LastModified = _dateTime.NowUtc;
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
