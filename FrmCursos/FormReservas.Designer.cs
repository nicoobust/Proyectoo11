namespace Presentacion
{
    partial class FormReservas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormReservas));
            cboEstudiantes = new ComboBox();
            cboInstructores = new ComboBox();
            lblEstudiantes = new Label();
            lblInstructores = new Label();
            dtpInicio = new DateTimePicker();
            dtpFin = new DateTimePicker();
            lblInicio = new Label();
            lblFin = new Label();
            btnReservar = new Button();
            btnEliminar = new Button();
            dgvReservas = new DataGridView();
            label1 = new Label();
            btnModificar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            // 
            // cboEstudiantes
            // 
            cboEstudiantes.BackColor = Color.Linen;
            cboEstudiantes.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            cboEstudiantes.FormattingEnabled = true;
            cboEstudiantes.Location = new Point(21, 134);
            cboEstudiantes.Name = "cboEstudiantes";
            cboEstudiantes.Size = new Size(151, 28);
            cboEstudiantes.TabIndex = 0;
            // 
            // cboInstructores
            // 
            cboInstructores.BackColor = Color.Linen;
            cboInstructores.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            cboInstructores.FormattingEnabled = true;
            cboInstructores.Location = new Point(204, 134);
            cboInstructores.Name = "cboInstructores";
            cboInstructores.Size = new Size(151, 28);
            cboInstructores.TabIndex = 1;
            cboInstructores.SelectedIndexChanged += cboInstructores_SelectedIndexChanged;
            // 
            // lblEstudiantes
            // 
            lblEstudiantes.AutoSize = true;
            lblEstudiantes.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblEstudiantes.Location = new Point(51, 111);
            lblEstudiantes.Name = "lblEstudiantes";
            lblEstudiantes.Size = new Size(85, 20);
            lblEstudiantes.TabIndex = 2;
            lblEstudiantes.Text = "Estudiante";
            // 
            // lblInstructores
            // 
            lblInstructores.AutoSize = true;
            lblInstructores.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblInstructores.Location = new Point(234, 111);
            lblInstructores.Name = "lblInstructores";
            lblInstructores.Size = new Size(50, 20);
            lblInstructores.TabIndex = 3;
            lblInstructores.Text = "Curso";
            // 
            // dtpInicio
            // 
            dtpInicio.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            dtpInicio.Location = new Point(12, 234);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(250, 25);
            dtpInicio.TabIndex = 4;
            // 
            // dtpFin
            // 
            dtpFin.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            dtpFin.Location = new Point(268, 234);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new Size(250, 25);
            dtpFin.TabIndex = 5;
            // 
            // lblInicio
            // 
            lblInicio.AutoSize = true;
            lblInicio.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblInicio.Location = new Point(90, 211);
            lblInicio.Name = "lblInicio";
            lblInicio.Size = new Size(49, 20);
            lblInicio.TabIndex = 6;
            lblInicio.Text = "Inicio";
            // 
            // lblFin
            // 
            lblFin.AutoSize = true;
            lblFin.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblFin.Location = new Point(367, 211);
            lblFin.Name = "lblFin";
            lblFin.Size = new Size(31, 20);
            lblFin.TabIndex = 7;
            lblFin.Text = "Fin";
            // 
            // btnReservar
            // 
            btnReservar.BackColor = Color.PeachPuff;
            btnReservar.Font = new Font("Segoe UI Variable Small", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReservar.Location = new Point(78, 287);
            btnReservar.Name = "btnReservar";
            btnReservar.Size = new Size(94, 29);
            btnReservar.TabIndex = 8;
            btnReservar.Text = "Reservar";
            btnReservar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.PeachPuff;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(234, 287);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnCancelar_Click_1;
            // 
            // dgvReservas
            // 
            dgvReservas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Location = new Point(539, 13);
            dgvReservas.Margin = new Padding(3, 4, 3, 4);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.RowHeadersWidth = 51;
            dgvReservas.RowTemplate.Height = 25;
            dgvReservas.Size = new Size(491, 424);
            dgvReservas.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(37, 13);
            label1.Name = "label1";
            label1.Size = new Size(459, 80);
            label1.TabIndex = 12;
            label1.Text = resources.GetString("label1.Text");
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.PeachPuff;
            btnModificar.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnModificar.Location = new Point(151, 333);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(94, 29);
            btnModificar.TabIndex = 13;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            // 
            // FormReservas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Sienna;
            ClientSize = new Size(1042, 450);
            Controls.Add(btnModificar);
            Controls.Add(label1);
            Controls.Add(dgvReservas);
            Controls.Add(btnEliminar);
            Controls.Add(btnReservar);
            Controls.Add(lblFin);
            Controls.Add(lblInicio);
            Controls.Add(dtpFin);
            Controls.Add(dtpInicio);
            Controls.Add(lblInstructores);
            Controls.Add(lblEstudiantes);
            Controls.Add(cboInstructores);
            Controls.Add(cboEstudiantes);
            Name = "FormReservas";
            Text = "Reservas";
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboEstudiantes;
        private ComboBox cboInstructores;
        private Label lblEstudiantes;
        private Label lblInstructores;
        private DateTimePicker dtpInicio;
        private DateTimePicker dtpFin;
        private Label lblInicio;
        private Label lblFin;
        private Button btnReservar;
        private Button btnEliminar;
        private DataGridView dgvReservas;
        private Label label1;
        private Button btnModificar;
    }
}