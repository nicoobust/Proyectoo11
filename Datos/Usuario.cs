using System;

namespace Datos
{
    public enum RolUsuario
    {
        Estudiante = 1,
        Instructor = 2,
        Administrador = 3
    }

    public class Usuario
    {
        public string Correo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public RolUsuario Rol { get; set; }

        // Id del perfil (Estudiante.Id / Instructores.Id / Administrador.Id)
        public int PerfilId { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public Usuario() { }

        public Usuario(string correo, string password, RolUsuario rol, int perfilId)
        {
            Correo = correo;
            Password = password;
            Rol = rol;
            PerfilId = perfilId;
        }
    }

    public class Administrador
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public Administrador() { }

        public Administrador(int id, string nombre, string correo)
        {
            Id = id;
            Nombre = nombre;
            Correo = correo;
        }
    }
}
