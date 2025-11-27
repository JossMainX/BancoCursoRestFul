using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Wrappers
{
    //Clase Generica
    public class Response<T> //T permite cualquier tipo de dato
    {
        //Propiedades necesarias
        public bool Succeeded { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; }
        public  T Data { get; set; }

        public Response()
        {
            
        }

        //Esta clase va a ser una clase generica que da formato bonito para las respuestas, como quien dice.
        public Response(T data, string message = null)
        {
            Succeeded = true; //Confirma y Salio bien
            Message = message; //Pasa el mensaje
            Data = data; //Sube la data
        }

        //Pasamos solo el mensaje
        public Response(string message)
        {
            Succeeded = false; //No salio bien
            Message = message; //pasa el mensaje
        }
        //Comando Listo y tipo de respuesta
    }
}
