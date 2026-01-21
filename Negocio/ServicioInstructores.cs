using System;
using System.Collections.Generic;
using System.Linq;
using Datos;

namespace Negocio
{
    public class ServicioInstructores
    {
        private readonly IRepositorio<Instructores> _repo;
        private List<Instructores> ObtenerListaNormalizada()
        {
            var lista = _repo.ObtenerTodos() ?? new List<Instructores>();

            bool hayIdsInvalidos = lista.Any(x => x.Id <= 0);
            bool hayDuplicados = lista.Where(x => x.Id > 0)
                .GroupBy(x => x.Id)
                .Any(g => g.Count() > 1);

            if (!hayIdsInvalidos && !hayDuplicados)
                return lista;

            int nextId = lista.Where(x => x.Id > 0).Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
            var usados = new HashSet<int>();

            foreach (var x in lista)
            {
                if (x.Id > 0 && usados.Add(x.Id))
                    continue;

                x.Id = nextId;
                usados.Add(x.Id);
                nextId++;
            }

            _repo.GuardarTodos(lista);
            return lista;
        }
        public ServicioInstructores(IRepositorio<Instructores> repo)
        {
            _repo = repo;
        }

        /*   public List<Instructores> Listar()
              => (_repo.ObtenerTodos() ?? new List<Instructores>())
                  .OrderBy(i => i.apellidos)
                  .ThenBy(i => i.nombres)
                  .ToList(); */
        public List<Instructores> Listar()
      => ObtenerListaNormalizada()
          .OrderBy(i => i.apellidos)
          .ThenBy(i => i.nombres)
          .ToList();

        public Instructores? ObtenerPorId(int id)
            => Listar().FirstOrDefault(i => i.Id == id);

        public void Agregar(Instructores i)
        {
            Validar(i);

            //  var lista = _repo.ObtenerTodos() ?? new List<Instructores>();
            var lista = ObtenerListaNormalizada();

            if (lista.Any(x => x.identificacion.Equals(i.identificacion, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Ya existe un instructor con esa identificación.");

            if (lista.Any(x => x.email.Equals(i.email, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Ya existe un instructor con ese correo.");

            int nuevoId = lista.Any() ? lista.Max(x => x.Id) + 1 : 1;
            i.Id = nuevoId;

            lista.Add(i);
            _repo.GuardarTodos(lista);
        }

        public void Actualizar(Instructores i)
        {
            if (i == null) throw new ArgumentNullException(nameof(i));
            if (i.Id <= 0) throw new ArgumentException("Id inválido.");

            Validar(i);

            // var lista = _repo.ObtenerTodos() ?? new List<Instructores>();

            var lista = ObtenerListaNormalizada();


            var existente = lista.FirstOrDefault(x => x.Id == i.Id);
            if (existente == null)
                throw new InvalidOperationException("No se encontró el instructor a actualizar.");

            bool identRepetida = lista.Any(x => x.identificacion.Equals(i.identificacion, StringComparison.OrdinalIgnoreCase) && x.Id != i.Id);
            if (identRepetida) throw new InvalidOperationException("La identificación ya está siendo usada por otro instructor.");

            bool emailRepetido = lista.Any(x => x.email.Equals(i.email, StringComparison.OrdinalIgnoreCase) && x.Id != i.Id);
            if (emailRepetido) throw new InvalidOperationException("El correo ya está siendo usado por otro instructor.");

            existente.nombres = i.nombres;
            existente.apellidos = i.apellidos;
            existente.identificacion = i.identificacion;
            existente.email = i.email;
            existente.Especialidad = i.Especialidad;
            existente.Estado = i.Estado;

            _repo.GuardarTodos(lista);
        }

        public void Eliminar(int id)
        {
            if (id <= 0) throw new ArgumentException("Id inválido.");

           // var lista = _repo.ObtenerTodos() ?? new List<Instructores>();

            var lista = ObtenerListaNormalizada();
            var existente = lista.FirstOrDefault(x => x.Id == id);
            if (existente == null)
                throw new InvalidOperationException("No se encontró el instructor a eliminar.");

            lista.Remove(existente);
            _repo.GuardarTodos(lista);
        }

      
        public void Eliminar(Instructores inst)
        {
            if (inst == null) throw new ArgumentNullException(nameof(inst));

            // Caso normal
            if (inst.Id > 0)
            {
                Eliminar(inst.Id);
                return;
            }

            // Caso especial: Id = 0
            if (string.IsNullOrWhiteSpace(inst.identificacion) || string.IsNullOrWhiteSpace(inst.email))
                throw new ArgumentException("No se puede eliminar: faltan identificación o correo.");

            var lista = _repo.ObtenerTodos() ?? new List<Instructores>();

            var existente = lista.FirstOrDefault(x =>
                x.identificacion.Equals(inst.identificacion, StringComparison.OrdinalIgnoreCase)
                && x.email.Equals(inst.email, StringComparison.OrdinalIgnoreCase));

            if (existente == null)
                throw new InvalidOperationException("No se encontró el instructor a eliminar.");

            lista.Remove(existente);
            _repo.GuardarTodos(lista);
        }

        private static void Validar(Instructores i)
        {
            if (i == null) throw new ArgumentNullException(nameof(i));
            if (string.IsNullOrWhiteSpace(i.nombres)) throw new ArgumentException("Nombres obligatorios.");
            if (string.IsNullOrWhiteSpace(i.apellidos)) throw new ArgumentException("Apellidos obligatorios.");
            if (string.IsNullOrWhiteSpace(i.identificacion)) throw new ArgumentException("Identificación obligatoria.");
            if (string.IsNullOrWhiteSpace(i.email)) throw new ArgumentException("Correo obligatorio.");
            if (!i.email.Contains("@")) throw new ArgumentException("Correo no válido.");
            if (string.IsNullOrWhiteSpace(i.Especialidad)) throw new ArgumentException("Especialidad obligatoria.");
        }
    }
}
