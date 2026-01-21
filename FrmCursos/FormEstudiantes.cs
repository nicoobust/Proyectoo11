using System;
using System.Collections.Generic;
using System.Linq;
﻿using Datos;
using Negocio;
using System.ComponentModel;
using System.Windows.Forms;
using Utilidades;

namespace Presentacion
{
    public partial class FormEstudiantes : Form
    {
        private BindingList<Estudiante> _lista = new BindingList<Estudiante>();
        private readonly JsonRepositorio<Estudiante> _repo;

        public FormEstudiantes()
        {
            InitializeComponent();
            ThemeHelper.ApplyTheme(this);

            _repo = new JsonRepositorio<Estudiante>("estudiantes.json");

            dgvEstudiantes.AutoGenerateColumns = true;
            dgvEstudiantes.DataSource = _lista;

            // Conexion de los clicks
            btnGuardar.Click += btnGuardar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnProbarReserva.Click += btnProbarReserva_Click;

            // Cuando se selecciona una fila, llena campos
            dgvEstudiantes.SelectionChanged += dgvEstudiantes_SelectionChanged;

            CargarEstudiantes();
        }

        private void CargarEstudiantes()
        {
            _lista.Clear();
            var existentes = _repo.ObtenerTodos() ?? new List<Estudiante>();
            foreach (var e in existentes) _lista.Add(e);
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            txtNombre.Clear();
            txtId.Clear();
            txtCorreo.Clear();
            txtCedula.Clear();
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtId.Text) ||
                    string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                    string.IsNullOrWhiteSpace(txtCedula.Text))
                    throw new FormatException("Complete todos los campos.");

                if (!int.TryParse(txtId.Text, out int id))
                    throw new FormatException("ID debe ser numérico.");

                // Evita IDs repetidos
                if (_lista.Any(x => x.Id == id))
                    throw new InvalidOperationException("Ya existe un estudiante con ese ID.");

                var nuevo = new Estudiante(txtNombre.Text, id, txtCorreo.Text, txtCedula.Text)
                {
                    FechaRegistro = DateTime.Now
                };

                _lista.Add(nuevo);
                _repo.GuardarTodos(_lista.ToList());

                MessageBox.Show("Estudiante guardado ");
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormEstudiantes), nameof(btnGuardar_Click));
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            txtNombre.Clear();
            txtId.Clear();
            txtCorreo.Clear();
            txtCedula.Clear();
            txtNombre.Focus();
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvEstudiantes.CurrentRow?.DataBoundItem is not Estudiante est)
                    throw new InvalidOperationException("Seleccione un estudiante en la tabla.");

                if (!int.TryParse(txtId.Text, out int id))
                    throw new FormatException("ID debe ser numérico.");

                // Si cambia ID, valida no duplicar con otro
                if (_lista.Any(x => x.Id == id && !ReferenceEquals(x, est)))
                    throw new InvalidOperationException("Ese ID ya está usado por otro estudiante.");

                est.nombre = txtNombre.Text;
                est.Id = id;
                est.correo = txtCorreo.Text;
                est.cedula = txtCedula.Text;

                dgvEstudiantes.Refresh();
                _repo.GuardarTodos(_lista.ToList());

                MessageBox.Show("Actualizado ");
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormEstudiantes), nameof(btnActualizar_Click));
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            txtNombre.Clear();
            txtId.Clear();
            txtCorreo.Clear();
            txtCedula.Clear();
            txtNombre.Focus();
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvEstudiantes.CurrentRow?.DataBoundItem is not Estudiante est)
                    throw new InvalidOperationException("Seleccione un estudiante en la tabla.");

                _lista.Remove(est);
                _repo.GuardarTodos(_lista.ToList());

                MessageBox.Show("Eliminado ");
            }
            catch (Exception ex)
            {
                Logger.Log(ex, nameof(FormEstudiantes), nameof(btnEliminar_Click));
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            txtNombre.Clear();
            txtId.Clear();
            txtCorreo.Clear();
            txtCedula.Clear();
            txtNombre.Focus();
        }

        private void btnProbarReserva_Click(object? sender, EventArgs e)
        {

            if (dgvEstudiantes.CurrentRow?.DataBoundItem is Estudiante est)
                new FormReservas(est.Id).Show();
            else
                new FormReservas().Show();
            txtNombre.Clear();
            txtId.Clear();
            txtCorreo.Clear();
            txtCedula.Clear();
            txtNombre.Focus();
        }

        private void dgvEstudiantes_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvEstudiantes.CurrentRow?.DataBoundItem is Estudiante est)
            {
                txtNombre.Text = est.nombre;
                txtId.Text = est.Id.ToString();
                txtCorreo.Text = est.correo;
                txtCedula.Text = est.cedula;
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {

        }


        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtId.Clear();
            txtCorreo.Clear();
            txtCedula.Clear();
            txtCorreo.Clear();
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnProbarReserva_Click_1(object sender, EventArgs e)
        {
            FormReservas frm = new FormReservas();
            this.Hide();
            frm.ShowDialog();
            this.Close();
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {

        }
    }
}
