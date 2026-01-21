using System;

namespace Datos
{
    public class Cursos
    {
        public string codigo { get; set; } = string.Empty;
        public string nombre { get; set; } = string.Empty;
        public int CupoMaximo { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public bool Estado { get; set; } = true;

        // Relación: el curso pertenece a un instructor
        public int InstructorId { get; set; }

        // Necesario para JSON
        public Cursos() { }

        public Cursos(string codigo, string nombre, int cupoMaximo, string descripcion, bool estado, int instructorId = 0)
        {
            this.codigo = codigo;
            this.nombre = nombre;
            CupoMaximo = cupoMaximo;
            Descripcion = descripcion;
            Estado = estado;
            InstructorId = instructorId;
        }
    }
}
