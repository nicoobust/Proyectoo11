using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class Estudiante
    {
        public string? nombre { get; set; }
        public int Id { get; set; }
        public string? correo { get; set; }
        public string?  cedula { get; set; }
        public DateTime FechaRegistro { get; set; }


        //Necesario para el Json
         
         public Estudiante()
        {

        }
        

        public Estudiante(string nombre, int Id, string correo, string cedula)
        {
            this.nombre = nombre;
            this.Id = Id;
            this.correo = correo;
            this.cedula = cedula;
        }

    }
}
