using System;
using System.IO;
using System.Windows.Forms;
using Datos;
using Negocio;
using Utilidades;

namespace Presentacion
{
    public partial class FormLogin : Form
    {
        private readonly ServicioAuth _auth;

        public FormLogin()
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);
            pictureBox1.ImageLocation = Path.Combine(Application.StartupPath, "Resources", "eeee.jpg");
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

            // Repositorios
            var repoUsuarios = new JsonRepositorio<Usuario>("usuarios.json");
            var repoEstudiantes = new JsonRepositorio<Estudiante>("estudiantes.json");
            var repoInstructores = new JsonRepositorio<Instructores>("instructores.json");
            var repoAdmins = new JsonRepositorio<Administrador>("administradores.json");

            _auth = new ServicioAuth(repoUsuarios, repoEstudiantes, repoInstructores, repoAdmins);

            txtContraseña.UseSystemPasswordChar = true;

            btnIniciarSesion.Click += BtnIniciarSesion_Click;
            btnRegistrarme.Click += BtnRegistrarme_Click;
        }

        private void BtnRegistrarme_Click(object? sender, EventArgs e)
        {
            try
            {
                var frm = new FormMenu();
                Hide();
                frm.ShowDialog();
                Show();
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormLogin), nameof(BtnRegistrarme_Click));
                MessageBox.Show("No se pudo abrir el registro.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnIniciarSesion_Click(object? sender, EventArgs e)
        {
            try
            {
                var correo = txtCorreo.Text.Trim();
                var pass = txtContraseña.Text;

                var u = _auth.Login(correo, pass);
                SesionActual.Iniciar(u);

                var dash = new FormDashboard();
                Hide();
                dash.ShowDialog();
                Show();

                // Al cerrar dashboard, limpiamos
                txtContraseña.Clear();
                txtCorreo.Focus();
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormLogin), nameof(BtnIniciarSesion_Click));
                MessageBox.Show(ex.Message, "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
