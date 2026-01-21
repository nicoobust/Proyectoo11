using System;
using System.Collections.Generic;
using System.Linq;
using Datos;

namespace Negocio
{
    public class ServicioCursos
    {
        private readonly IRepositorio<Cursos> _repo;

        public ServicioCursos(IRepositorio<Cursos> repo)
        {
            _repo = repo;
        }

        public List<Cursos> Listar()
            => (_repo.ObtenerTodos() ?? new List<Cursos>())
                .OrderBy(c => c.codigo)
                .ToList();

        public List<Cursos> ListarPorInstructor(int instructorId)
            => Listar().Where(c => c.InstructorId == instructorId).ToList();

        public Cursos? ObtenerPorCodigo(string codigo)
            => Listar().FirstOrDefault(c => c.codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));

        public void Agregar(Cursos curso)
        {
            Validar(curso);

            var lista = _repo.ObtenerTodos() ?? new List<Cursos>();

            if (lista.Any(c => c.codigo.Equals(curso.codigo, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Ya existe un curso con ese código.");

            lista.Add(curso);
            _repo.GuardarTodos(lista);
        }

        public void Actualizar(Cursos curso)
        {
            if (curso == null) throw new ArgumentNullException(nameof(curso));
            if (string.IsNullOrWhiteSpace(curso.codigo)) throw new ArgumentException("Código obligatorio.");

            Validar(curso);

            var lista = _repo.ObtenerTodos() ?? new List<Cursos>();
            var existente = lista.FirstOrDefault(c => c.codigo.Equals(curso.codigo, StringComparison.OrdinalIgnoreCase));
            if (existente == null)
                throw new InvalidOperationException("No se encontró el curso para actualizar.");

            existente.nombre = curso.nombre;
            existente.CupoMaximo = curso.CupoMaximo;
            existente.Descripcion = curso.Descripcion;
            existente.Estado = curso.Estado;
            existente.InstructorId = curso.InstructorId;

            _repo.GuardarTodos(lista);
        }

        public void Eliminar(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("Código obligatorio.");

            var lista = _repo.ObtenerTodos() ?? new List<Cursos>();
            var existente = lista.FirstOrDefault(c => c.codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
            if (existente == null)
                throw new InvalidOperationException("No se encontró el curso a eliminar.");

            lista.Remove(existente);
            _repo.GuardarTodos(lista);
        }

        private static void Validar(Cursos c)
        {
            if (c == null) throw new ArgumentNullException(nameof(c));
            if (string.IsNullOrWhiteSpace(c.codigo)) throw new ArgumentException("Código obligatorio.");
            if (string.IsNullOrWhiteSpace(c.nombre)) throw new ArgumentException("Nombre obligatorio.");
            if (c.CupoMaximo <= 0) throw new ArgumentException("El cupo máximo debe ser mayor a 0.");
        }
    }
}
