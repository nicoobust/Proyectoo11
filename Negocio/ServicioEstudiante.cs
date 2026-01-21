using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class ServicioEstudiante
    {
        public readonly IRepositorio<Estudiante> _repositorio;

        public ServicioEstudiante(IRepositorio<Estudiante> _repositorio)
        {
            this._repositorio = _repositorio;
        }

        public void Registrar(Estudiante estudiante)
        {
            Validar(estudiante);

            var lista = _repositorio.ObtenerTodos();

            // asignar Id autoincremental
            int nuevoId = lista.Any() ? lista.Max(e => e.Id) + 1 : 1;
            estudiante.Id = nuevoId;

            // Fecha de registro del estudiante
            estudiante.FechaRegistro = DateTime.Now;

            lista.Add(estudiante);
            _repositorio.GuardarTodos(lista);
        }
        public List<Estudiante> ObtenerEstudiantes()
        {
            return _repositorio.ObtenerTodos();
        }
        private static void Requerido(string? valor, string campo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException($"{campo} es obligatorio.");
        }

        private static void ValidarEmail(string? correo)
        {
            Requerido(correo, "Correo");
            if (!correo!.Contains("@"))
                throw new ArgumentException("El correo electrónico no es válido.");
        }

        private static void ValidarCedula(string? cedula)
        {
            Requerido(cedula, "Cédula");
            if (cedula!.Length != 10 || !cedula.All(char.IsDigit))
                throw new ArgumentException("La cédula debe tener 10 dígitos numéricos.");
        }

        public void Validar(Estudiante e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));

            Requerido(e.nombre, "Nombre");
            ValidarCedula(e.cedula);
            ValidarEmail(e.correo);

            var existe = _repositorio.ObtenerTodos().Any(est => est.cedula == e.cedula);
            if (existe)
                throw new ArgumentException("Ya existe un estudiante con esta cédula.");
        }

        public void registrar(Estudiante estudiante)
        {
            Validar(estudiante);

            var lista = _repositorio.ObtenerTodos();
            estudiante.Id = lista.Any() ? lista.Max(e => e.Id) + 1 : 1;
            estudiante.FechaRegistro = DateTime.Now;

            lista.Add(estudiante);
            _repositorio.GuardarTodos(lista);
        }


        public void Actualizar(Estudiante estudiante)
        {
            if (estudiante.Id <= 0)
                throw new Exception("El Id del estudiante no es válido para actualizar.");

            Validar(estudiante);

            var lista = _repositorio.ObtenerTodos();

            var existente = lista.FirstOrDefault(e => e.Id == estudiante.Id);
            if (existente == null)
                throw new Exception("No se encontró el estudiante a actualizar.");

            // Validar que la nueva cédula no esté usada por OTRO estudiante
            bool cedulaRepetida = lista.Any(e => e.cedula == estudiante.cedula
                                              && e.Id != estudiante.Id);
            if (cedulaRepetida)
                throw new Exception("La cédula ya está siendo usada por otro estudiante.");

            // Actualizar campos
            existente.nombre = estudiante.nombre;
            existente.cedula = estudiante.cedula;
            existente.correo = estudiante.correo;
            // existente.FechaRegistro se suele mantener igual

            _repositorio.GuardarTodos(lista);
        }
        //Buscar estudiante por la cedula
        public Estudiante? BuscarPorCedula(string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula))
                throw new Exception("Debe ingresar una cédula para buscar.");

            var lista = _repositorio.ObtenerTodos();
            return lista.FirstOrDefault(e => e.cedula == cedula);
        }

        //ELIMINAR
        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new Exception("El Id no es válido.");

            var lista = _repositorio.ObtenerTodos();
            var existente = lista.FirstOrDefault(e => e.Id == id);

            if (existente == null)
                throw new Exception("No se encontró el estudiante a eliminar.");

            lista.Remove(existente);
            _repositorio.GuardarTodos(lista);
        }

        public List<Estudiante> Listar()
        {
            return _repositorio.ObtenerTodos();
        }
    }
}
