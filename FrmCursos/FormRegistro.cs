using System;
using System.Windows.Forms;
using Datos;
using Negocio;
using Utilidades;

namespace Presentacion
{
    public partial class FormRegistro : Form
    {
        private readonly RolUsuario _rol;
        private readonly ServicioAuth _auth;

        public FormRegistro(RolUsuario rol)
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);
            _rol = rol;

            var repoUsuarios = new JsonRepositorio<Usuario>("usuarios.json");
            var repoEstudiantes = new JsonRepositorio<Estudiante>("estudiantes.json");
            var repoInstructores = new JsonRepositorio<Instructores>("instructores.json");
            var repoAdmins = new JsonRepositorio<Administrador>("administradores.json");
            _auth = new ServicioAuth(repoUsuarios, repoEstudiantes, repoInstructores, repoAdmins);

            txtContraseña.UseSystemPasswordChar = true;
            txtConfirmar.UseSystemPasswordChar = true;

            btnCrearCuenta.Click += BtnCrearCuenta_Click;
            btnCancelar.Click += (_, __) => Close();

            PrepararUI();
        }

        private void PrepararUI()
        {
            // Ajuste visual por rol
            if (_rol == RolUsuario.Estudiante)
            {
                Text = "Registro - Estudiante";
                lblApellidos.Visible = false;
                txtApellidos.Visible = false;
                lblEspecialidad.Visible = false;
                txtEspecialidad.Visible = false;
            }
            else if (_rol == RolUsuario.Instructor)
            {
                Text = "Registro - Instructor";
                lblCedula.Text = "Identificación:";
            }
            else // Admin
            {
                Text = "Registro - Administrador";
                lblCedula.Visible = false;
                txtCedula.Visible = false;
                lblApellidos.Visible = false;
                txtApellidos.Visible = false;
                lblEspecialidad.Visible = false;
                txtEspecialidad.Visible = false;
            }
        }

        private void BtnCrearCuenta_Click(object? sender, EventArgs e)
        {
            try
            {
                if (txtContraseña.Text != txtConfirmar.Text)
                    throw new ArgumentException("Las contraseñas no coinciden.");

                Usuario u;

                if (_rol == RolUsuario.Estudiante)
                {
                    u = _auth.RegistrarEstudiante(
                        nombre: txtNombre.Text.Trim(),
                        cedula: txtCedula.Text.Trim(),
                        correo: txtCorreo.Text.Trim(),
                        password: txtContraseña.Text
                    );
                }
                else if (_rol == RolUsuario.Instructor)
                {
                    u = _auth.RegistrarInstructor(
                        nombres: txtNombre.Text.Trim(),
                        apellidos: txtApellidos.Text.Trim(),
                        identificacion: txtCedula.Text.Trim(),
                        correo: txtCorreo.Text.Trim(),
                        especialidad: txtEspecialidad.Text.Trim(),
                        password: txtContraseña.Text
                    );
                }
                else
                {
                    u = _auth.RegistrarAdmin(
                        nombre: txtNombre.Text.Trim(),
                        correo: txtCorreo.Text.Trim(),
                        password: txtContraseña.Text
                    );
                }

                MessageBox.Show("Cuenta creada. Ahora puedes iniciar sesión.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Close();
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormRegistro), nameof(BtnCrearCuenta_Click));
                MessageBox.Show(ex.Message, "Registro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
