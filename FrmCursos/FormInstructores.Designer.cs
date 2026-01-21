namespace Presentacion
{
    partial class FormInstructores
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            chkActivo = new CheckBox();
            dgvInstructores = new DataGridView();
            txtIdentificacion = new TextBox();
            txtNombres = new TextBox();
            txtApellidos = new TextBox();
            txtEspecialidad = new TextBox();
            txtCorreo = new TextBox();
            btnAgregar = new Button();
            btnEstudiantes = new Button();
            btnEliminar = new Button();
            btnModificar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvInstructores).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(2, 27);
            label1.Name = "label1";
            label1.Size = new Size(112, 20);
            label1.TabIndex = 0;
            label1.Text = "Identificación:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(393, 27);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 1;
            label2.Text = "Nombres:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(393, 71);
            label3.Name = "label3";
            label3.Size = new Size(81, 20);
            label3.TabIndex = 2;
            label3.Text = "Apellidos:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 75);
            label4.Name = "label4";
            label4.Size = new Size(103, 20);
            label4.TabIndex = 3;
            label4.Text = "Especialidad:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(53, 126);
            label5.Name = "label5";
            label5.Size = new Size(61, 20);
            label5.TabIndex = 4;
            label5.Text = "Correo:";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            chkActivo.Location = new Point(120, 156);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(77, 24);
            chkActivo.TabIndex = 5;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // dgvInstructores
            // 
            dgvInstructores.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvInstructores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInstructores.Location = new Point(8, 251);
            dgvInstructores.Margin = new Padding(3, 4, 3, 4);
            dgvInstructores.Name = "dgvInstructores";
            dgvInstructores.RowHeadersWidth = 51;
            dgvInstructores.RowTemplate.Height = 25;
            dgvInstructores.Size = new Size(780, 258);
            dgvInstructores.TabIndex = 11;
            // 
            // txtIdentificacion
            // 
            txtIdentificacion.BackColor = Color.Linen;
            txtIdentificacion.Location = new Point(120, 24);
            txtIdentificacion.Name = "txtIdentificacion";
            txtIdentificacion.Size = new Size(218, 27);
            txtIdentificacion.TabIndex = 12;
            // 
            // txtNombres
            // 
            txtNombres.BackColor = Color.Linen;
            txtNombres.Location = new Point(472, 20);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(218, 27);
            txtNombres.TabIndex = 13;
            // 
            // txtApellidos
            // 
            txtApellidos.BackColor = Color.Linen;
            txtApellidos.Location = new Point(474, 68);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(218, 27);
            txtApellidos.TabIndex = 14;
            // 
            // txtEspecialidad
            // 
            txtEspecialidad.BackColor = Color.Linen;
            txtEspecialidad.Location = new Point(120, 75);
            txtEspecialidad.Name = "txtEspecialidad";
            txtEspecialidad.Size = new Size(218, 27);
            txtEspecialidad.TabIndex = 15;
            // 
            // txtCorreo
            // 
            txtCorreo.BackColor = Color.Linen;
            txtCorreo.Location = new Point(120, 123);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(218, 27);
            txtCorreo.TabIndex = 16;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.PeachPuff;
            btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAgregar.Location = new Point(75, 199);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(94, 29);
            btnAgregar.TabIndex = 17;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // btnEstudiantes
            // 
            btnEstudiantes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEstudiantes.BackColor = Color.PeachPuff;
            btnEstudiantes.Location = new Point(682, 175);
            btnEstudiantes.Name = "btnEstudiantes";
            btnEstudiantes.Size = new Size(94, 41);
            btnEstudiantes.TabIndex = 18;
            btnEstudiantes.Text = "Estudiantes";
            btnEstudiantes.UseVisualStyleBackColor = false;
            btnEstudiantes.Click += btnEstudiantes_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.PeachPuff;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(337, 199);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 19;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.PeachPuff;
            btnModificar.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnModificar.Location = new Point(204, 199);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(94, 29);
            btnModificar.TabIndex = 20;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            // 
            // FormInstructores
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Sienna;
            ClientSize = new Size(800, 522);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEstudiantes);
            Controls.Add(btnAgregar);
            Controls.Add(txtCorreo);
            Controls.Add(txtEspecialidad);
            Controls.Add(txtApellidos);
            Controls.Add(txtNombres);
            Controls.Add(txtIdentificacion);
            Controls.Add(dgvInstructores);
            Controls.Add(chkActivo);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormInstructores";
            Text = "Instructores";
            ((System.ComponentModel.ISupportInitialize)dgvInstructores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private CheckBox chkActivo;
        private DataGridView dgvInstructores;
        private TextBox txtIdentificacion;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtEspecialidad;
        private TextBox txtCorreo;
        private Button btnAgregar;
        private Button btnEstudiantes;
        private Button btnEliminar;
        private Button btnModificar;
    }
}