

namespace Presentacion
{
    partial class FormCursos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCodigo = new Label();
            lblNombre = new Label();
            lblDescripcion = new Label();
            lblCupoMaximo = new Label();
            chkActivo = new CheckBox();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            txtDescripcion = new TextBox();
            txtCupoMaximo = new TextBox();
            btnAgregar = new Button();
            dgvCursos = new DataGridView();
            btnInstructores = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCursos).BeginInit();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblCodigo.Location = new Point(79, 47);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(64, 20);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(73, 83);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(71, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblDescripcion.Location = new Point(50, 118);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(96, 20);
            lblDescripcion.TabIndex = 2;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblCupoMaximo
            // 
            lblCupoMaximo.AutoSize = true;
            lblCupoMaximo.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblCupoMaximo.Location = new Point(23, 211);
            lblCupoMaximo.Name = "lblCupoMaximo";
            lblCupoMaximo.Size = new Size(112, 20);
            lblCupoMaximo.TabIndex = 3;
            lblCupoMaximo.Text = "Cupo Maximo:";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            chkActivo.Location = new Point(283, 212);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(77, 24);
            chkActivo.TabIndex = 4;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = Color.Linen;
            txtCodigo.Location = new Point(152, 40);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(263, 27);
            txtCodigo.TabIndex = 5;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.Linen;
            txtNombre.Location = new Point(152, 80);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(263, 27);
            txtNombre.TabIndex = 6;
            // 
            // txtDescripcion
            // 
            txtDescripcion.BackColor = Color.Linen;
            txtDescripcion.Location = new Point(152, 118);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(496, 84);
            txtDescripcion.TabIndex = 7;
            // 
            // txtCupoMaximo
            // 
            txtCupoMaximo.BackColor = Color.Linen;
            txtCupoMaximo.Location = new Point(152, 208);
            txtCupoMaximo.Name = "txtCupoMaximo";
            txtCupoMaximo.Size = new Size(125, 27);
            txtCupoMaximo.TabIndex = 8;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.PeachPuff;
            btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAgregar.Location = new Point(152, 241);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(94, 29);
            btnAgregar.TabIndex = 9;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click_1;
            // 
            // dgvCursos
            // 
            dgvCursos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCursos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCursos.Location = new Point(8, 277);
            dgvCursos.Margin = new Padding(3, 4, 3, 4);
            dgvCursos.Name = "dgvCursos";
            dgvCursos.RowHeadersWidth = 51;
            dgvCursos.RowTemplate.Height = 25;
            dgvCursos.Size = new Size(780, 170);
            dgvCursos.TabIndex = 10;
            // 
            // btnInstructores
            // 
            btnInstructores.BackColor = Color.PeachPuff;
            btnInstructores.Location = new Point(675, 241);
            btnInstructores.Name = "btnInstructores";
            btnInstructores.Size = new Size(94, 29);
            btnInstructores.TabIndex = 11;
            btnInstructores.Text = "Instructores";
            btnInstructores.UseVisualStyleBackColor = false;
            btnInstructores.Click += btnInstructores_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.PeachPuff;
            btnModificar.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnModificar.Location = new Point(262, 242);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(94, 29);
            btnModificar.TabIndex = 12;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.PeachPuff;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(383, 242);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // FormCursos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Sienna;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnInstructores);
            Controls.Add(dgvCursos);
            Controls.Add(btnAgregar);
            Controls.Add(txtCupoMaximo);
            Controls.Add(txtDescripcion);
            Controls.Add(txtNombre);
            Controls.Add(txtCodigo);
            Controls.Add(chkActivo);
            Controls.Add(lblCupoMaximo);
            Controls.Add(lblDescripcion);
            Controls.Add(lblNombre);
            Controls.Add(lblCodigo);
            Name = "FormCursos";
            Text = "Cursos";
            ((System.ComponentModel.ISupportInitialize)dgvCursos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCodigo;
        private Label lblNombre;
        private Label lblDescripcion;
        private Label lblCupoMaximo;
        private CheckBox chkActivo;
        private TextBox txtCodigo;
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private TextBox txtCupoMaximo;
        private Button btnAgregar;
        private DataGridView dgvCursos;
        private Button btnInstructores;
        private Button btnModificar;
        private Button btnEliminar;
    }
}

