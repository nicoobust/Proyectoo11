using System;
using System.Collections.Generic;
using System.Linq;
using Datos;

namespace Negocio
{
    public class ServicioAuth
    {
        private readonly IRepositorio<Usuario> _repoUsuarios;
        private readonly IRepositorio<Estudiante> _repoEstudiantes;
        private readonly IRepositorio<Instructores> _repoInstructores;
        private readonly IRepositorio<Administrador> _repoAdmins;

        public ServicioAuth(
            IRepositorio<Usuario> repoUsuarios,
            IRepositorio<Estudiante> repoEstudiantes,
            IRepositorio<Instructores> repoInstructores,
            IRepositorio<Administrador> repoAdmins)
        {
            _repoUsuarios = repoUsuarios;
            _repoEstudiantes = repoEstudiantes;
            _repoInstructores = repoInstructores;
            _repoAdmins = repoAdmins;
        }

        public Usuario Login(string correo, string password)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Correo y contraseña son obligatorios.");

            var usuarios = _repoUsuarios.ObtenerTodos() ?? new List<Usuario>();
            var u = usuarios.FirstOrDefault(x =>
                x.Correo.Equals(correo.Trim(), StringComparison.OrdinalIgnoreCase)
                && x.Password == password);

            if (u == null)
                throw new InvalidOperationException("Credenciales inválidas.");

            return u;
        }

        public Usuario RegistrarEstudiante(string nombre, string cedula, string correo, string password)
        {
            ValidarPassword(password);
            ValidarCorreo(correo);

            var usuarios = _repoUsuarios.ObtenerTodos() ?? new List<Usuario>();
            if (usuarios.Any(x => x.Correo.Equals(correo.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Ya existe una cuenta con ese correo.");

            var estudiantes = _repoEstudiantes.ObtenerTodos() ?? new List<Estudiante>();
            if (estudiantes.Any(e => e.cedula == cedula))
                throw new InvalidOperationException("Ya existe un estudiante con esa cédula.");

            int nuevoId = estudiantes.Any() ? estudiantes.Max(e => e.Id) + 1 : 1;
            var est = new Estudiante(nombre, nuevoId, correo.Trim(), cedula) { FechaRegistro = DateTime.Now };
            estudiantes.Add(est);
            _repoEstudiantes.GuardarTodos(estudiantes);

            var u = new Usuario(correo.Trim(), password, RolUsuario.Estudiante, nuevoId) { FechaRegistro = DateTime.Now };
            usuarios.Add(u);
            _repoUsuarios.GuardarTodos(usuarios);

            return u;
        }

        public Usuario RegistrarInstructor(string nombres, string apellidos, string identificacion, string correo, string especialidad, string password)
        {
            ValidarPassword(password);
            ValidarCorreo(correo);

            var usuarios = _repoUsuarios.ObtenerTodos() ?? new List<Usuario>();
            if (usuarios.Any(x => x.Correo.Equals(correo.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Ya existe una cuenta con ese correo.");

            var instructores = _repoInstructores.ObtenerTodos() ?? new List<Instructores>();
            if (instructores.Any(i => i.identificacion.Equals(identificacion, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Ya existe un instructor con esa identificación.");

            int nuevoId = instructores.Any() ? instructores.Max(i => i.Id) + 1 : 1;

            var inst = new Instructores(nombres, apellidos, identificacion, correo.Trim(), especialidad, true, nuevoId);
            instructores.Add(inst);
            _repoInstructores.GuardarTodos(instructores);

            var u = new Usuario(correo.Trim(), password, RolUsuario.Instructor, nuevoId) { FechaRegistro = DateTime.Now };
            usuarios.Add(u);
            _repoUsuarios.GuardarTodos(usuarios);

            return u;
        }

        public Usuario RegistrarAdmin(string nombre, string correo, string password)
        {
            ValidarPassword(password);
            ValidarCorreo(correo);

            var usuarios = _repoUsuarios.ObtenerTodos() ?? new List<Usuario>();
            if (usuarios.Any(x => x.Correo.Equals(correo.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Ya existe una cuenta con ese correo.");

            var admins = _repoAdmins.ObtenerTodos() ?? new List<Administrador>();
            int nuevoId = admins.Any() ? admins.Max(a => a.Id) + 1 : 1;

            var admin = new Administrador(nuevoId, nombre, correo.Trim()) { FechaRegistro = DateTime.Now };
            admins.Add(admin);
            _repoAdmins.GuardarTodos(admins);

            var u = new Usuario(correo.Trim(), password, RolUsuario.Administrador, nuevoId) { FechaRegistro = DateTime.Now };
            usuarios.Add(u);
            _repoUsuarios.GuardarTodos(usuarios);

            return u;
        }

        private static void ValidarCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@"))
                throw new ArgumentException("Correo no válido.");
        }

        private static void ValidarPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
                throw new ArgumentException("La contraseña debe tener al menos 4 caracteres.");
        }
    }
}
