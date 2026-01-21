using System;

namespace Datos
{
    public enum EstadoReserva
    {
        Activa,
        Cancelada
    }

    public class Reserva
    {
        public int Id { get; set; }
        public int EstudianteId { get; set; }
        public int InstructorId { get; set; }

        // Se reserva por curso
        public string CursoCodigo { get; set; } = string.Empty;

        // Horario de la clase
        public DateTime Inicio { get; set; }
        public DateTime Fin { get; set; }

        // Control de estado
        public EstadoReserva Estado { get; set; } = EstadoReserva.Activa;

        // Auditoría básica
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public Reserva() { }

        public Reserva(int id, int estudianteId, int instructorId, string cursoCodigo, DateTime inicio, DateTime fin)
        {
            Id = id;
            EstudianteId = estudianteId;
            InstructorId = instructorId;
            CursoCodigo = cursoCodigo;
            Inicio = inicio;
            Fin = fin;
        }
    }
}
