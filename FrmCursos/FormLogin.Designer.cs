namespace Presentacion
{
    partial class FormLogin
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
            lblCorreo = new Label();
            lblContraseña = new Label();
            btnIniciarSesion = new Button();
            btnRegistrarme = new Button();
            txtCorreo = new TextBox();
            txtContraseña = new TextBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblCorreo.Location = new Point(26, 188);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(61, 20);
            lblCorreo.TabIndex = 0;
            lblCorreo.Text = "Correo:";
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblContraseña.Location = new Point(2, 251);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(95, 20);
            lblContraseña.TabIndex = 1;
            lblContraseña.Text = "Contraseña:";
            // 
            // btnIniciarSesion
            // 
            btnIniciarSesion.BackColor = Color.SandyBrown;
            btnIniciarSesion.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnIniciarSesion.Location = new Point(59, 315);
            btnIniciarSesion.Name = "btnIniciarSesion";
            btnIniciarSesion.Size = new Size(185, 29);
            btnIniciarSesion.TabIndex = 2;
            btnIniciarSesion.Text = "Iniciar Sesión";
            btnIniciarSesion.UseVisualStyleBackColor = false;
            // 
            // btnRegistrarme
            // 
            btnRegistrarme.BackColor = Color.SandyBrown;
            btnRegistrarme.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRegistrarme.Location = new Point(272, 315);
            btnRegistrarme.Name = "btnRegistrarme";
            btnRegistrarme.Size = new Size(185, 29);
            btnRegistrarme.TabIndex = 3;
            btnRegistrarme.Text = "Registrarme";
            btnRegistrarme.UseVisualStyleBackColor = false;
            // 
            // txtCorreo
            // 
            txtCorreo.BackColor = Color.Linen;
            txtCorreo.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txtCorreo.Location = new Point(103, 188);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(329, 27);
            txtCorreo.TabIndex = 4;
            // 
            // txtContraseña
            // 
            txtContraseña.BackColor = Color.Linen;
            txtContraseña.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txtContraseña.Location = new Point(103, 248);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(329, 27);
            txtContraseña.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Sienna;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(135, 74);
            label1.Name = "label1";
            label1.Size = new Size(242, 84);
            label1.TabIndex = 6;
            label1.Text = "         Bienvenid@\r\nInicia sesión o regístrate\r\n\r\n";
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = Properties.Resources.eeeee1;
            pictureBox1.Image = Properties.Resources.eeeee1;
            pictureBox1.Location = new Point(492, -24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(309, 477);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Sienna;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(txtContraseña);
            Controls.Add(txtCorreo);
            Controls.Add(btnRegistrarme);
            Controls.Add(btnIniciarSesion);
            Controls.Add(lblContraseña);
            Controls.Add(lblCorreo);
            Name = "FormLogin";
            Text = "Principal";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCorreo;
        private Label lblContraseña;
        private Button btnIniciarSesion;
        private Button btnRegistrarme;
        private TextBox txtCorreo;
        private TextBox txtContraseña;
        private Label label1;
        private PictureBox pictureBox1;
    }
}