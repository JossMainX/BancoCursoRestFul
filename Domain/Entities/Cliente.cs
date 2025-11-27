using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    //Se hace publico   
    public class Cliente : AudiTableBaseEntity //Heredamos de la Base
    {
        //Propiedades de Cliente
        private int _edad; //Propiedad Edad generada por logica
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaDeNacimiento {  get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public int Edad
        {
            //Logica referente a edad
            get
            {
                //Substrae de la fecha de Nacimiento con Ticks
                if (this._edad <= 0) //Al hacerlo asi hace que los años que sean contados se desplazen uno mas del original por eso el -1
                {
                    this._edad = new DateTime(DateTime.Now.Subtract(this.FechaDeNacimiento).Ticks).Year - 1;
                }
                return this._edad;
            }
        }
    }
}
