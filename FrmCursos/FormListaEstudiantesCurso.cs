using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Datos;
using Negocio;

namespace Presentacion
{
    public class FormListaEstudiantesCurso : Form
    {
        private readonly string _cursoCodigo;

        private readonly JsonRepositorio<Reserva> _repoReservas = new JsonRepositorio<Reserva>("reservas.json");
        private readonly JsonRepositorio<Estudiante> _repoEstudiantes = new JsonRepositorio<Estudiante>("estudiantes.json");

        private DataGridView dgv = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = true };

        public FormListaEstudiantesCurso(string cursoCodigo)
        {
            _cursoCodigo = cursoCodigo;
            Text = $"Estudiantes - {_cursoCodigo}";
            Width = 800;
            Height = 450;

            Controls.Add(dgv);
            ThemeHelper.ApplyTheme(this);
            Load += (_, __) => Cargar();
        }

        private void Cargar()
        {
            var reservas = (_repoReservas.ObtenerTodos() ?? new List<Reserva>())
                .Where(r => r.CursoCodigo.Equals(_cursoCodigo, StringComparison.OrdinalIgnoreCase) && r.Estado == EstadoReserva.Activa)
                .ToList();

            var estudiantes = _repoEstudiantes.ObtenerTodos() ?? new List<Estudiante>();

            var data = reservas
                .Select(r => estudiantes.FirstOrDefault(e => e.Id == r.EstudianteId))
                .Where(e => e != null)
                .Select(e => new { e!.Id, e.nombre, e.cedula, e.correo })
                .Distinct()
                .ToList();

            dgv.DataSource = data;
        }
    }
}
