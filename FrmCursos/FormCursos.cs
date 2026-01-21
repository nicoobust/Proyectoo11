using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Datos;
using Negocio;
using Utilidades;

namespace Presentacion
{
    public partial class FormCursos : Form
    {
        private readonly JsonRepositorio<Cursos> _repoCursos;
        private readonly JsonRepositorio<Instructores> _repoInstructores;

        private List<Cursos> _cursos = new();
        private List<Instructores> _instructores = new();

        private readonly int? _instructorIdVista;
        private readonly bool _soloLectura;

        // Controles extra (sin tocar diseñador)
        private readonly ComboBox cboInstructor = new ComboBox();
        private readonly Label lblInstructor = new Label();
        private readonly Button btnVerEstudiantes = new Button();

        public FormCursos()
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);

            _repoCursos = new JsonRepositorio<Cursos>("cursos.json");
            _repoInstructores = new JsonRepositorio<Instructores>("instructores.json");

            PrepararControlesExtra();

            btnModificar.Click += BtnModificar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            dgvCursos.SelectionChanged += DgvCursos_SelectionChanged;

            ObtenerCursos();
            CargarInstructores();
            RefrescarGrid();
        }

        // Vista para instructor (solo sus cursos)
        public FormCursos(int instructorId) : this()
        {
            _instructorIdVista = instructorId;
            _soloLectura = true;
            AplicarPermisosInstructor();
        }

        private void PrepararControlesExtra()
        {
            lblInstructor.Text = "Instructor:";
            lblInstructor.AutoSize = true;
            lblInstructor.Location = new System.Drawing.Point(430, 214);
            Controls.Add(lblInstructor);

            cboInstructor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboInstructor.Location = new System.Drawing.Point(510, 211);
            cboInstructor.Width = 230;
            Controls.Add(cboInstructor);

            btnVerEstudiantes.Text = "Ver estudiantes";
            btnVerEstudiantes.Location = new System.Drawing.Point(500, 242);
            btnVerEstudiantes.Size = new System.Drawing.Size(140, 29);
            btnVerEstudiantes.Visible = false;
            btnVerEstudiantes.Click += (_, __) =>
            {
                if (dgvCursos.CurrentRow?.DataBoundItem is not Cursos c) return;
                new FormListaEstudiantesCurso(c.codigo).ShowDialog();
            };
            Controls.Add(btnVerEstudiantes);
        }

        private void AplicarPermisosInstructor()
        {
            Text = "Mis cursos (Instructor)";
            txtCodigo.Enabled = false;

            btnAgregar.Enabled = false;
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnInstructores.Enabled = false;

            cboInstructor.Enabled = false;
            btnVerEstudiantes.Visible = true;
        }

        private void ObtenerCursos()
        {
            try
            {
                _cursos = _repoCursos.ObtenerTodos().ToList();
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormCursos), nameof(ObtenerCursos));
                _cursos = new List<Cursos>();
            }
        }

        private void CargarInstructores()
        {
            try
            {
                // Normaliza Ids (evita Id = 0 o duplicados) para que InstructorId se guarde correctamente en Cursos
                var srv = new ServicioInstructores(_repoInstructores);
                _instructores = srv.Listar() ?? new List<Instructores>();
                cboInstructor.DataSource = _instructores;
                // Mostrar nombre + apellido para facilitar selección
                cboInstructor.DisplayMember = "nombres";
                cboInstructor.ValueMember = "Id";

                // Si hay instructores cargados, asegurar que exista una selección válida
                if (_instructores.Count > 0 && (cboInstructor.SelectedValue == null || (cboInstructor.SelectedValue is int v && v <= 0)))
                {
                    cboInstructor.SelectedValue = _instructores[0].Id;
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormCursos), nameof(CargarInstructores));
                _instructores = new List<Instructores>();
            }
        }

        private void RefrescarGrid()
        {
            IEnumerable<Cursos> data = _cursos;

            if (_instructorIdVista.HasValue)
                data = data.Where(c => c.InstructorId == _instructorIdVista.Value);

            dgvCursos.DataSource = null;
            dgvCursos.DataSource = data.ToList();
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Ingrese el código del curso.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del curso.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtCupoMaximo.Text, out int cupo) || cupo <= 0)
            {
                MessageBox.Show("Cupo máximo debe ser un número mayor a 0.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private Cursos CrearCursoDesdeFormulario()
        {
            int instructorId = 0;
            if (cboInstructor.SelectedValue is int idSel)
                instructorId = idSel;

            return new Cursos(
                txtCodigo.Text.Trim(),
                txtNombre.Text.Trim(),
                int.Parse(txtCupoMaximo.Text),
                txtDescripcion.Text.Trim(),
                chkActivo.Checked,
                instructorId
            );
        }

        private void LimpiarFormulario()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtCupoMaximo.Clear();
            chkActivo.Checked = false;
            if (!_soloLectura) txtCodigo.Enabled = true;
            txtCodigo.Focus();
        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (_soloLectura) return;

                if (!ValidarFormulario())
                    return;

                var nuevoCurso = CrearCursoDesdeFormulario();

                bool existe = _cursos.Any(c => c.codigo.Equals(nuevoCurso.codigo, StringComparison.OrdinalIgnoreCase));
                if (existe)
                    throw new InvalidOperationException("Ya existe un curso con ese código.");

                _cursos.Add(nuevoCurso);
                _repoCursos.GuardarTodos(_cursos);

                RefrescarGrid();
                LimpiarFormulario();

                MessageBox.Show("Curso registrado correctamente.",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show("No se pudo acceder al archivo de cursos.",
                                "Error de archivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Log(ex, nameof(FormCursos), nameof(btnAgregar_Click_1));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Logger.Log(ex, nameof(FormCursos), nameof(btnAgregar_Click_1));
            }
        }

        private void BtnModificar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_soloLectura) return;

                if (dgvCursos.CurrentRow?.DataBoundItem is not Cursos seleccionado)
                    throw new InvalidOperationException("Seleccione un curso en la tabla.");

                if (!ValidarFormulario())
                    return;

                var actualizado = CrearCursoDesdeFormulario();

                // No permitir cambiar a código ya existente (excepto el mismo)
                bool codigoRepetido = _cursos.Any(c =>
                    c.codigo.Equals(actualizado.codigo, StringComparison.OrdinalIgnoreCase)
                    && !ReferenceEquals(c, seleccionado));

                if (codigoRepetido)
                    throw new InvalidOperationException("Ya existe un curso con ese código.");

                seleccionado.codigo = actualizado.codigo;
                seleccionado.nombre = actualizado.nombre;
                seleccionado.CupoMaximo = actualizado.CupoMaximo;
                seleccionado.Descripcion = actualizado.Descripcion;
                seleccionado.Estado = actualizado.Estado;
                seleccionado.InstructorId = actualizado.InstructorId;

                _repoCursos.GuardarTodos(_cursos);

                RefrescarGrid();
                LimpiarFormulario();

                MessageBox.Show("Curso modificado.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormCursos), nameof(BtnModificar_Click));
                MessageBox.Show(ex.Message, "Modificar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_soloLectura) return;

                if (dgvCursos.CurrentRow?.DataBoundItem is not Cursos seleccionado)
                    throw new InvalidOperationException("Seleccione un curso en la tabla.");

                var resp = MessageBox.Show($"¿Eliminar el curso {seleccionado.codigo}?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resp != DialogResult.Yes) return;

                _cursos.Remove(seleccionado);
                _repoCursos.GuardarTodos(_cursos);

                RefrescarGrid();
                LimpiarFormulario();

                MessageBox.Show("Curso eliminado.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormCursos), nameof(BtnEliminar_Click));
                MessageBox.Show(ex.Message, "Eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvCursos_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvCursos.CurrentRow?.DataBoundItem is Cursos c)
            {
                txtCodigo.Text = c.codigo;
                txtNombre.Text = c.nombre;
                txtDescripcion.Text = c.Descripcion;
                txtCupoMaximo.Text = c.CupoMaximo.ToString();
                chkActivo.Checked = c.Estado;

                if (_instructores.Any())
                {
                    cboInstructor.SelectedValue = c.InstructorId;
                }

                if (_soloLectura)
                    txtCodigo.Enabled = false;
            }
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e) { }

        private void btnInstructores_Click(object sender, EventArgs e)
        {
            var frm = new FormInstructores();
            Hide();
            frm.ShowDialog();
            Close();
        }
    }
}
