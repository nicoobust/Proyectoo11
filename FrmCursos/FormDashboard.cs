using System;
using System.Drawing;
using System.Windows.Forms;
using Datos;

namespace Presentacion
{
    public class FormDashboard : Form
    {
        private Label lblTitulo = new Label();

        private Button btnCursos = new Button();
        private Button btnInstructores = new Button();
        private Button btnEstudiantes = new Button();
        private Button btnReservas = new Button();
        private Button btnMisCursos = new Button();
        private Button btnReservasInstructor = new Button();
        private Button btnReportes = new Button();
        private Button btnCerrarSesion = new Button();

        public FormDashboard()
        {
            Text = "Menú";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 800;
            Height = 450;

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitulo.Location = new Point(25, 20);
            Controls.Add(lblTitulo);

            int x = 30, y = 80, w = 220, h = 50, gap = 12;

            ConfigBtn(btnMisCursos, "Mis cursos", x, y, w, h); y += h + gap;
            ConfigBtn(btnReservas, "Reservas", x, y, w, h); y += h + gap;
            ConfigBtn(btnReservasInstructor, "Reservas (Instructor)", x, y, w, h); y += h + gap;
            ConfigBtn(btnCursos, "Gestionar cursos", x, y, w, h); y += h + gap;
            ConfigBtn(btnInstructores, "Gestionar instructores", x, y, w, h); y += h + gap;
            ConfigBtn(btnEstudiantes, "Gestionar estudiantes", x, y, w, h); y += h + gap;
            ConfigBtn(btnReportes, "Reportes", x, y, w, h); y += h + gap;

            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.Width = 140;
            btnCerrarSesion.Height = 35;
            btnCerrarSesion.Location = new Point(Width - 190, Height - 110);
            btnCerrarSesion.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCerrarSesion.Click += (_, __) => { SesionActual.Cerrar(); Close(); };
            Controls.Add(btnCerrarSesion);

            btnCursos.Click += (_, __) => new FormCursos().ShowDialog();
            btnInstructores.Click += (_, __) => new FormInstructores().ShowDialog();
            btnEstudiantes.Click += (_, __) => new FormEstudiantes().ShowDialog();
            btnReservas.Click += (_, __) =>
            {
                if (!SesionActual.HaySesion) return;
                var u = SesionActual.Usuario!;
                if (u.Rol == RolUsuario.Estudiante)
                    new FormReservas(u.PerfilId).ShowDialog();
                else
                    new FormReservas().ShowDialog(); // admin
            };

            btnMisCursos.Click += (_, __) =>
            {
                if (!SesionActual.HaySesion) return;
                var u = SesionActual.Usuario!;
                if (u.Rol == RolUsuario.Estudiante)
                    new FormMisCursos(u.PerfilId).ShowDialog();
                else if (u.Rol == RolUsuario.Instructor)
                    new FormCursos(u.PerfilId).ShowDialog(); // Mis cursos del instructor
            };

            btnReservasInstructor.Click += (_, __) =>
            {
                if (!SesionActual.HaySesion) return;
                var u = SesionActual.Usuario!;
                if (u.Rol == RolUsuario.Instructor)
                    new FormReservasInstructor(u.PerfilId).ShowDialog();
            };

            btnReportes.Click += (_, __) => new FormReportes().ShowDialog();

            AplicarPermisos();

            ThemeHelper.ApplyTheme(this);
        }

        private void ConfigBtn(Button b, string text, int x, int y, int w, int h)
        {
            b.Text = text;
            b.Location = new Point(x, y);
            b.Width = w;
            b.Height = h;
            Controls.Add(b);
        }

        private void AplicarPermisos()
        {
            if (!SesionActual.HaySesion)
            {
                lblTitulo.Text = "Sin sesión";
                return;
            }

            var u = SesionActual.Usuario!;
            lblTitulo.Text = $"Bienvenid@ ({u.Rol}) - {u.Correo}";

            // Ocultar todo, y activar por rol
            btnCursos.Visible = false;
            btnInstructores.Visible = false;
            btnEstudiantes.Visible = false;
            btnReservas.Visible = false;
            btnMisCursos.Visible = false;
            btnReservasInstructor.Visible = false;
            btnReportes.Visible = false;

            if (u.Rol == RolUsuario.Estudiante)
            {
                btnMisCursos.Visible = true;
                btnReservas.Visible = true;
            }
            else if (u.Rol == RolUsuario.Instructor)
            {
                btnMisCursos.Visible = true;            // Mis cursos
                btnReservasInstructor.Visible = true;   // Ver reservas
            }
            else // Administrador
            {
                btnCursos.Visible = true;
                btnInstructores.Visible = true;
                btnEstudiantes.Visible = true;
                btnReservas.Visible = true;
                btnReportes.Visible = true;
            }
        }
    }
}
