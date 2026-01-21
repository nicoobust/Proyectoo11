using System;

namespace Datos
{
    public class Instructores
    {
        public string nombres { get; set; } = string.Empty;
        public string apellidos { get; set; } = string.Empty;
        public string identificacion { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public bool Estado { get; set; } = true;
        public int Id { get; set; }

        // Necesario para JSON
        public Instructores() { }

        public Instructores(string nombres, string apellidos, string identificacion, string email, string especialidad, bool estado, int id = 0)
        {
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.identificacion = identificacion;
            this.email = email;
            Especialidad = especialidad;
            Estado = estado;
            Id = id;
        }
    }
}
