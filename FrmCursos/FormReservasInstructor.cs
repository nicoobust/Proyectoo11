using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Datos;
using Negocio;

namespace Presentacion
{
    public class FormReservasInstructor : Form
    {
        private readonly int _instructorId;

        private readonly JsonRepositorio<Reserva> _repoReservas = new JsonRepositorio<Reserva>("reservas.json");
        private readonly JsonRepositorio<Cursos> _repoCursos = new JsonRepositorio<Cursos>("cursos.json");
        private readonly JsonRepositorio<Estudiante> _repoEstudiantes = new JsonRepositorio<Estudiante>("estudiantes.json");

        private DataGridView dgv = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = true };

        public FormReservasInstructor(int instructorId)
        {
            _instructorId = instructorId;
            Text = "Reservas recibidas";
            Width = 900;
            Height = 450;
            Controls.Add(dgv);

            ThemeHelper.ApplyTheme(this);

            Load += (_, __) => Cargar();
        }

        private void Cargar()
        {
            var reservas = (_repoReservas.ObtenerTodos() ?? new List<Reserva>())
                .Where(r => r.InstructorId == _instructorId && r.Estado == EstadoReserva.Activa)
                .ToList();

            var cursos = _repoCursos.ObtenerTodos() ?? new List<Cursos>();
            var estudiantes = _repoEstudiantes.ObtenerTodos() ?? new List<Estudiante>();

            var data = reservas
                .Select(r =>
                {
                    var c = cursos.FirstOrDefault(x => x.codigo.Equals(r.CursoCodigo, StringComparison.OrdinalIgnoreCase));
                    var e = estudiantes.FirstOrDefault(x => x.Id == r.EstudianteId);

                    return new
                    {
                        ReservaId = r.Id,
                        CursoCodigo = r.CursoCodigo,
                        Curso = c?.nombre ?? "(sin nombre)",
                        Estudiante = e?.nombre ?? "(sin nombre)",
                        Inicio = r.Inicio,
                        Fin = r.Fin
                    };
                })
                .OrderBy(x => x.Inicio)
                .ToList();

            dgv.DataSource = data;
        }
    }
}
