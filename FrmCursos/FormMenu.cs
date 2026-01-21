using System;
using System.Windows.Forms;
using Datos;

namespace Presentacion
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);

            btnEstudiante.Click += (_, __) => AbrirRegistro(RolUsuario.Estudiante);
            btnInstructor.Click += (_, __) => AbrirRegistro(RolUsuario.Instructor);
            btnAdministrador.Click += (_, __) => AbrirRegistro(RolUsuario.Administrador);
        }

        private void AbrirRegistro(RolUsuario rol)
        {
            var frm = new FormRegistro(rol);
            Hide();
            frm.ShowDialog();
            Close();
        }
    }
}
