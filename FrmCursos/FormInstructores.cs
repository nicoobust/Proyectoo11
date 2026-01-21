using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Datos;
using Negocio;
using Utilidades;

namespace Presentacion
{
    public partial class FormInstructores : Form
    {
        private BindingList<Instructores> _listaInstructores = new BindingList<Instructores>();

        private readonly JsonRepositorio<Instructores> _repositorio = new JsonRepositorio<Instructores>("instructores.json");
        private readonly ServicioInstructores _servicio;

        public FormInstructores()
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);

            _servicio = new ServicioInstructores(_repositorio);

            dgvInstructores.AutoGenerateColumns = true;
            dgvInstructores.DataSource = _listaInstructores;

            btnAgregar.Click += BtnAgregar_Click;
            btnModificar.Click += BtnModificar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            dgvInstructores.SelectionChanged += DgvInstructores_SelectionChanged;

            CargarInstructores();
        }

        private void CargarInstructores()
        {
            _listaInstructores.Clear();
            foreach (var inst in _servicio.Listar())
                _listaInstructores.Add(inst);
        }

        private Instructores CrearDesdeFormulario(int idExistente = 0)
        {
            return new Instructores(
                nombres: txtNombres.Text.Trim(),
                apellidos: txtApellidos.Text.Trim(),
                identificacion: txtIdentificacion.Text.Trim(),
                email: txtCorreo.Text.Trim(),
                especialidad: txtEspecialidad.Text.Trim(),
                estado: chkActivo.Checked,
                id: idExistente
            );
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            try
            {
                var nuevo = CrearDesdeFormulario();
                _servicio.Agregar(nuevo);
                CargarInstructores();

                MessageBox.Show("Instructor registrado correctamente.",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormInstructores), nameof(BtnAgregar_Click));
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnModificar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvInstructores.CurrentRow?.DataBoundItem is not Instructores inst)
                    throw new InvalidOperationException("Seleccione un instructor en la tabla.");

                var actualizado = CrearDesdeFormulario(inst.Id);
                _servicio.Actualizar(actualizado);

                CargarInstructores();
                MessageBox.Show("Instructor modificado.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormInstructores), nameof(BtnModificar_Click));
                MessageBox.Show(ex.Message, "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvInstructores.CurrentRow?.DataBoundItem is not Instructores inst)
                    throw new InvalidOperationException("Seleccione un instructor en la tabla.");

                var resp = MessageBox.Show($"¿Eliminar instructor {inst.nombres} {inst.apellidos}?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resp != DialogResult.Yes) return;

                // Permite eliminar también registros antiguos con Id = 0
                _servicio.Eliminar(inst);
                CargarInstructores();

                MessageBox.Show("Instructor eliminado.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormInstructores), nameof(BtnEliminar_Click));
                MessageBox.Show(ex.Message, "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvInstructores_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvInstructores.CurrentRow?.DataBoundItem is Instructores inst)
            {
                txtIdentificacion.Text = inst.identificacion;
                txtNombres.Text = inst.nombres;
                txtApellidos.Text = inst.apellidos;
                txtEspecialidad.Text = inst.Especialidad;
                txtCorreo.Text = inst.email;
                chkActivo.Checked = inst.Estado;
            }
        }

        private void LimpiarCampos()
        {
            txtIdentificacion.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtEspecialidad.Clear();
            txtCorreo.Clear();
            chkActivo.Checked = false;
            txtIdentificacion.Focus();
        }

        private void btnEstudiantes_Click(object sender, EventArgs e)
        {
            FormEstudiantes frm = new FormEstudiantes();
            Hide();
            frm.ShowDialog();
            Close();
        }
    }
}
