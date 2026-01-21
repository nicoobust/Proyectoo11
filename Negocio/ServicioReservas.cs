using System;
using System.Collections.Generic;
using System.Linq;
using Datos;

namespace Negocio
{
    public class ServicioReservas
    {
        private readonly IRepositorio<Reserva> _repo;
        private readonly IRepositorio<Cursos> _repoCursos;

        public ServicioReservas(IRepositorio<Reserva> repoReservas, IRepositorio<Cursos> repoCursos)
        {
            _repo = repoReservas;
            _repoCursos = repoCursos;
        }

        // Modificar reserva (mantiene el mismo Id, revalida cupos y cruces)
        public void Modificar(int reservaId, string cursoCodigo, DateTime inicio, DateTime fin)
        {
            if (reservaId <= 0) throw new ArgumentException("Id de reserva inválido.");

            ValidarRango(inicio, fin);

            if (string.IsNullOrWhiteSpace(cursoCodigo))
                throw new ArgumentException("Debe seleccionar un curso.");

            var cursos = _repoCursos.ObtenerTodos() ?? new List<Cursos>();
            var curso = cursos.FirstOrDefault(c =>
                c.codigo.Equals(cursoCodigo, StringComparison.OrdinalIgnoreCase) && c.Estado);

            if (curso == null)
                throw new InvalidOperationException("El curso seleccionado no existe o está inactivo.");

            var reservas = _repo.ObtenerTodos() ?? new List<Reserva>();
            var actual = reservas.FirstOrDefault(r => r.Id == reservaId);
            if (actual == null)
                throw new KeyNotFoundException("No existe la reserva.");

            if (actual.Estado == EstadoReserva.Cancelada)
                throw new InvalidOperationException("No se puede modificar una reserva cancelada.");

            int instructorIdNuevo = curso.InstructorId;

            // Considerar solo activas y excluir la misma reserva para validar cruces/cupos
            var activas = reservas
                .Where(r => r.Estado == EstadoReserva.Activa && r.Id != reservaId)
                .ToList();

            // Validar cupos por curso
            int cuposOcupados = activas.Count(r => r.CursoCodigo.Equals(cursoCodigo, StringComparison.OrdinalIgnoreCase));
            if (cuposOcupados >= curso.CupoMaximo)
                throw new InvalidOperationException("No hay cupos disponibles para este curso.");

            // Cruce de instructor
            bool cruceInstructor = activas.Any(r =>
                r.InstructorId == instructorIdNuevo && SeCruzan(inicio, fin, r.Inicio, r.Fin));

            if (cruceInstructor)
                throw new InvalidOperationException("El instructor ya tiene una reserva en ese horario.");

            // Cruce de estudiante (se mantiene el estudiante original)
            bool cruceEstudiante = activas.Any(r =>
                r.EstudianteId == actual.EstudianteId && SeCruzan(inicio, fin, r.Inicio, r.Fin));

            if (cruceEstudiante)
                throw new InvalidOperationException("El estudiante ya tiene una reserva en ese horario.");

            // Aplicar cambios
            actual.CursoCodigo = cursoCodigo;
            actual.InstructorId = instructorIdNuevo;
            actual.Inicio = inicio;
            actual.Fin = fin;

            _repo.GuardarTodos(reservas);
        }

        // Crear reserva
        public void Reservar(int estudianteId, string cursoCodigo, DateTime inicio, DateTime fin)
        {
            ValidarRango(inicio, fin);

            if (string.IsNullOrWhiteSpace(cursoCodigo))
                throw new ArgumentException("Debe seleccionar un curso.");

            var cursos = _repoCursos.ObtenerTodos() ?? new List<Cursos>();
            var curso = cursos.FirstOrDefault(c => c.codigo.Equals(cursoCodigo, StringComparison.OrdinalIgnoreCase) && c.Estado);
            if (curso == null)
                throw new InvalidOperationException("El curso seleccionado no existe o está inactivo.");

            int instructorId = curso.InstructorId;

            var reservas = _repo.ObtenerTodos() ?? new List<Reserva>();
            var activas = reservas.Where(r => r.Estado == EstadoReserva.Activa).ToList();

            // Validar cupos por curso (solo activas)
            int cuposOcupados = activas.Count(r => r.CursoCodigo.Equals(cursoCodigo, StringComparison.OrdinalIgnoreCase));
            if (cuposOcupados >= curso.CupoMaximo)
                throw new InvalidOperationException("No hay cupos disponibles para este curso.");

            // Cruce de instructor
            bool cruceInstructor = activas.Any(r =>
                r.InstructorId == instructorId && SeCruzan(inicio, fin, r.Inicio, r.Fin));

            if (cruceInstructor)
                throw new InvalidOperationException("El instructor ya tiene una reserva en ese horario.");

            // Cruce de estudiante
            bool cruceEstudiante = activas.Any(r =>
                r.EstudianteId == estudianteId && SeCruzan(inicio, fin, r.Inicio, r.Fin));

            if (cruceEstudiante)
                throw new InvalidOperationException("El estudiante ya tiene una reserva en ese horario.");

            int nuevoId = reservas.Count == 0 ? 1 : reservas.Max(r => r.Id) + 1;

            reservas.Add(new Reserva
            {
                Id = nuevoId,
                EstudianteId = estudianteId,
                InstructorId = instructorId,
                CursoCodigo = cursoCodigo,
                Inicio = inicio,
                Fin = fin,
                Estado = EstadoReserva.Activa,
                FechaRegistro = DateTime.Now
            });

            _repo.GuardarTodos(reservas);
        }

        // Cancelar reserva (se marca cancelada)
        public void Cancelar(int reservaId)
        {
            var reservas = _repo.ObtenerTodos() ?? new List<Reserva>();

            var r = reservas.FirstOrDefault(x => x.Id == reservaId);
            if (r == null)
                throw new KeyNotFoundException("No existe la reserva.");

            if (r.Estado == EstadoReserva.Cancelada)
                throw new InvalidOperationException("La reserva ya está cancelada.");

            r.Estado = EstadoReserva.Cancelada;
            _repo.GuardarTodos(reservas);
        }

        public List<Reserva> ListarTodas()
            => _repo.ObtenerTodos() ?? new List<Reserva>();

        public List<Reserva> ListarActivas()
            => ListarTodas().Where(r => r.Estado == EstadoReserva.Activa).ToList();

        public List<Reserva> ListarPorEstudiante(int estudianteId)
            => ListarTodas().Where(r => r.EstudianteId == estudianteId).ToList();

        public List<Reserva> ListarPorInstructor(int instructorId)
            => ListarTodas().Where(r => r.InstructorId == instructorId).ToList();

        private static void ValidarRango(DateTime inicio, DateTime fin)
        {
            if (inicio >= fin)
                throw new ArgumentException("El inicio debe ser menor que el fin.");

            if (inicio < DateTime.Now)
                throw new ArgumentException("No se puede reservar en el pasado.");
        }

        private static bool SeCruzan(DateTime inicioA, DateTime finA, DateTime inicioB, DateTime finB)
            => inicioA < finB && finA > inicioB;
    }
}
