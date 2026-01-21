using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Datos;
using Negocio;

namespace Presentacion
{
    public class FormMisCursos : Form
    {
        private readonly int _estudianteId;
        private readonly JsonRepositorio<Reserva> _repoReservas = new JsonRepositorio<Reserva>("reservas.json");
        private readonly JsonRepositorio<Cursos> _repoCursos = new JsonRepositorio<Cursos>("cursos.json");
        private readonly JsonRepositorio<Instructores> _repoInstructores = new JsonRepositorio<Instructores>("instructores.json");

        private DataGridView dgv = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = true };

        public FormMisCursos(int estudianteId)
        {
            _estudianteId = estudianteId;
            Text = "Mis cursos";
            Width = 900;
            Height = 450;
            Controls.Add(dgv);

            ThemeHelper.ApplyTheme(this);

            Load += (_, __) => Cargar();
        }

        private void Cargar()
        {
            var reservas = (_repoReservas.ObtenerTodos() ?? new List<Reserva>())
                .Where(r => r.EstudianteId == _estudianteId && r.Estado == EstadoReserva.Activa)
                .ToList();

            var cursos = _repoCursos.ObtenerTodos() ?? new List<Cursos>();
            var instructores = _repoInstructores.ObtenerTodos() ?? new List<Instructores>();

            var data = reservas
                .Select(r =>
                {
                    var c = cursos.FirstOrDefault(x => x.codigo.Equals(r.CursoCodigo, StringComparison.OrdinalIgnoreCase));
                    var i = instructores.FirstOrDefault(x => x.Id == r.InstructorId);

                    return new
                    {
                        CursoCodigo = r.CursoCodigo,
                        Curso = c?.nombre ?? "(sin nombre)",
                        Instructor = i == null ? "(sin instructor)" : $"{i.nombres} {i.apellidos}",
                        Inicio = r.Inicio,
                        Fin = r.Fin,
                        Estado = r.Estado.ToString()
                    };
                })
                .OrderBy(x => x.Inicio)
                .ToList();

            dgv.DataSource = data;
        }
    }
}
