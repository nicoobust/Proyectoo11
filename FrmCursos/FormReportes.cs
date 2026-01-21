using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Datos;
using Negocio;

namespace Presentacion
{
    public class FormReportes : Form
    {
        private readonly JsonRepositorio<Reserva> _repoReservas = new JsonRepositorio<Reserva>("reservas.json");
        private readonly JsonRepositorio<Cursos> _repoCursos = new JsonRepositorio<Cursos>("cursos.json");
        private readonly JsonRepositorio<Instructores> _repoInstructores = new JsonRepositorio<Instructores>("instructores.json");
        private readonly JsonRepositorio<Estudiante> _repoEstudiantes = new JsonRepositorio<Estudiante>("estudiantes.json");

        private DataGridView dgvCursos = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = true };
        private DataGridView dgvInstructores = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = true };
        private DataGridView dgvEstudiantes = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = true };

        public FormReportes()
        {
            Text = "Reportería";
            Width = 1000;
            Height = 600;

            var tabs = new TabControl { Dock = DockStyle.Fill };

            tabs.TabPages.Add(new TabPage("Cursos con más inscritos") { Controls = { dgvCursos } });
            tabs.TabPages.Add(new TabPage("Instructores más solicitados") { Controls = { dgvInstructores } });
            tabs.TabPages.Add(new TabPage("Estudiantes con más reservas activas") { Controls = { dgvEstudiantes } });

            Controls.Add(tabs);

            ThemeHelper.ApplyTheme(this);

            Load += (_, __) => Cargar();
        }

        private void Cargar()
        {
            var reservasActivas = (_repoReservas.ObtenerTodos() ?? new List<Reserva>())
                .Where(r => r.Estado == EstadoReserva.Activa)
                .ToList();

            var cursos = _repoCursos.ObtenerTodos() ?? new List<Cursos>();
            var instructores = _repoInstructores.ObtenerTodos() ?? new List<Instructores>();
            var estudiantes = _repoEstudiantes.ObtenerTodos() ?? new List<Estudiante>();

            var topCursos = reservasActivas
                .GroupBy(r => r.CursoCodigo)
                .Select(g =>
                {
                    var c = cursos.FirstOrDefault(x => x.codigo.Equals(g.Key, StringComparison.OrdinalIgnoreCase));
                    return new
                    {
                        CursoCodigo = g.Key,
                        Curso = c?.nombre ?? "(sin nombre)",
                        Inscritos = g.Count()
                    };
                })
                .OrderByDescending(x => x.Inscritos)
                .ToList();

            var topInstructores = reservasActivas
                .GroupBy(r => r.InstructorId)
                .Select(g =>
                {
                    var i = instructores.FirstOrDefault(x => x.Id == g.Key);
                    return new
                    {
                        InstructorId = g.Key,
                        Instructor = i == null ? "(sin instructor)" : $"{i.nombres} {i.apellidos}",
                        Reservas = g.Count()
                    };
                })
                .OrderByDescending(x => x.Reservas)
                .ToList();

            var topEstudiantes = reservasActivas
                .GroupBy(r => r.EstudianteId)
                .Select(g =>
                {
                    var e = estudiantes.FirstOrDefault(x => x.Id == g.Key);
                    return new
                    {
                        EstudianteId = g.Key,
                        Estudiante = e?.nombre ?? "(sin nombre)",
                        ReservasActivas = g.Count()
                    };
                })
                .OrderByDescending(x => x.ReservasActivas)
                .ToList();

            dgvCursos.DataSource = topCursos;
            dgvInstructores.DataSource = topInstructores;
            dgvEstudiantes.DataSource = topEstudiantes;
        }
    }
}
