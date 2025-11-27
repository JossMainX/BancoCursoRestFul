using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    //Sera Abstracta
    //Realmente no se requiere para crear un cliente como tal or que automaticamente lo vamos a generar
    //Y es por eso que estamos ocupando comandos especiales para crear nuestros recursos, es uno del os beneficios grandisimos de Impletar *<CQRS>*
    public abstract class AudiTableBaseEntity
    {
        //Propiedad Virtual Id
        public virtual int Id {  get; set; }
        public string CreatedBy { get; set; }
        public DateTime Created {  get; set; }
        public string LastModifiedBy { get; set; }
        public DateTime? LastModified { get; set; }

        //Esta es una clase o entidad Base, Basicamente como si estuvieramos usando el Patron Repositorio
        //Todas Entidades creadas heredaran de esta
    }
}
