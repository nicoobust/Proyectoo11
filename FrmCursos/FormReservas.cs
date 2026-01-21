using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Datos;
using Negocio;
using Utilidades;

namespace Presentacion
{
    public partial class FormReservas : Form
    {
        private readonly JsonRepositorio<Estudiante> _repoEstudiantes;
        private readonly JsonRepositorio<Cursos> _repoCursos;
        private readonly JsonRepositorio<Reserva> _repoReservas;
        private readonly ServicioReservas _servicioReservas;

        private BindingList<Reserva> _listaReservas = new();

        private int? _estudianteIdPreseleccionado;

        public FormReservas()
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);

            _repoEstudiantes = new JsonRepositorio<Estudiante>("estudiantes.json");
            _repoCursos = new JsonRepositorio<Cursos>("cursos.json");
            _repoReservas = new JsonRepositorio<Reserva>("reservas.json");

            _servicioReservas = new ServicioReservas(_repoReservas, _repoCursos);

            dgvReservas.AutoGenerateColumns = true;
            dgvReservas.DataSource = _listaReservas;

            // DateTimePickers con hora
            dtpInicio.Format = DateTimePickerFormat.Custom;
            dtpInicio.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpFin.Format = DateTimePickerFormat.Custom;
            dtpFin.CustomFormat = "yyyy-MM-dd HH:mm";

            // Eventos
            btnReservar.Click += btnReservar_Click;
            btnModificar.Click += BtnModificar_Click;
            btnEliminar.Click += btnCancelar_Click;
            dgvReservas.SelectionChanged += DgvReservas_SelectionChanged;

            CargarCombos();
            CargarReservas();
        }

        public FormReservas(int estudianteId) : this()
        {
            _estudianteIdPreseleccionado = estudianteId;
            if (cboEstudiantes.DataSource != null)
            {
                cboEstudiantes.SelectedValue = estudianteId;
                cboEstudiantes.Enabled = false;
            }
        }

        private void CargarCombos()
        {
            try
            {
                var estudiantes = _repoEstudiantes.ObtenerTodos() ?? new List<Estudiante>();
                var cursos = (_repoCursos.ObtenerTodos() ?? new List<Cursos>())
                    .Where(c => c.Estado)
                    .OrderBy(c => c.codigo)
                    .ToList();

                cboEstudiantes.DataSource = estudiantes;
                cboEstudiantes.DisplayMember = "nombre";
                cboEstudiantes.ValueMember = "Id";

                // Reutilizamos cboInstructores como combo de cursos (para no cambiar diseñador)
                cboInstructores.DataSource = cursos;
                cboInstructores.DisplayMember = "nombre";
                cboInstructores.ValueMember = "codigo";

                if (_estudianteIdPreseleccionado.HasValue)
                {
                    cboEstudiantes.SelectedValue = _estudianteIdPreseleccionado.Value;
                    cboEstudiantes.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormReservas), nameof(CargarCombos));
                MessageBox.Show("Error cargando estudiantes/cursos.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarReservas()
        {
            _listaReservas.Clear();
            var reservas = _repoReservas.ObtenerTodos() ?? new List<Reserva>();

            // Si es estudiante, solo ve sus reservas
            if (_estudianteIdPreseleccionado.HasValue)
                reservas = reservas.Where(r => r.EstudianteId == _estudianteIdPreseleccionado.Value).ToList();

            foreach (var r in reservas) _listaReservas.Add(r);
        }

        private void btnReservar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cboEstudiantes.SelectedValue == null || cboInstructores.SelectedValue == null)
                    throw new InvalidOperationException("Seleccione estudiante y curso.");

                int estudianteId = (int)cboEstudiantes.SelectedValue;
                string cursoCodigo = (string)cboInstructores.SelectedValue;

                DateTime inicio = dtpInicio.Value;
                DateTime fin = dtpFin.Value;

                _servicioReservas.Reservar(estudianteId, cursoCodigo, inicio, fin);

                MessageBox.Show("Reserva creada", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarReservas();
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormReservas), nameof(btnReservar_Click));
                MessageBox.Show(ex.Message, "No se pudo reservar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvReservas.CurrentRow?.DataBoundItem is not Reserva r)
                    throw new InvalidOperationException("Seleccione una reserva en la tabla.");

                _servicioReservas.Cancelar(r.Id);

                MessageBox.Show("Reserva cancelada", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarReservas();
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormReservas), nameof(btnCancelar_Click));
                MessageBox.Show(ex.Message, "No se pudo cancelar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnModificar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvReservas.CurrentRow?.DataBoundItem is not Reserva r)
                    throw new InvalidOperationException("Seleccione una reserva en la tabla.");

                if (cboInstructores.SelectedValue == null)
                    throw new InvalidOperationException("Seleccione un curso.");

                string cursoCodigo = (string)cboInstructores.SelectedValue;
                DateTime inicio = dtpInicio.Value;
                DateTime fin = dtpFin.Value;

                _servicioReservas.Modificar(r.Id, cursoCodigo, inicio, fin);

                MessageBox.Show("Reserva modificada", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarReservas();
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormReservas), nameof(BtnModificar_Click));
                MessageBox.Show(ex.Message, "No se pudo modificar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvReservas_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvReservas.CurrentRow?.DataBoundItem is not Reserva r) return;

            try
            {
                // Si no está preseleccionado, reflejar el estudiante de la reserva
                if (!_estudianteIdPreseleccionado.HasValue && cboEstudiantes.DataSource != null)
                    cboEstudiantes.SelectedValue = r.EstudianteId;

                // Curso
                if (cboInstructores.DataSource != null)
                    cboInstructores.SelectedValue = r.CursoCodigo;

                // Fechas
                dtpInicio.Value = r.Inicio;
                dtpFin.Value = r.Fin;
            }
            catch
            {
                // Evitar que un error de binding rompa la UI
            }
        }
        private void cboInstructores_SelectedIndexChanged(object sender, EventArgs e) { }
        private void btnCancelar_Click_1(object sender, EventArgs e) { }
    }
}
