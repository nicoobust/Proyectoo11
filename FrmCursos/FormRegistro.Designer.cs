namespace Presentacion
{
    partial class FormRegistro
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblNombre = new Label();
            lblApellidos = new Label();
            lblCedula = new Label();
            lblEspecialidad = new Label();
            lblCorreo = new Label();
            lblContraseña = new Label();
            lblConfirmar = new Label();
            label1 = new Label();
            txtNombre = new TextBox();
            txtApellidos = new TextBox();
            txtCedula = new TextBox();
            txtEspecialidad = new TextBox();
            txtCorreo = new TextBox();
            txtContraseña = new TextBox();
            txtConfirmar = new TextBox();
            btnCrearCuenta = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(52, 85);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(78, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombres:";
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblApellidos.Location = new Point(52, 127);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(81, 20);
            lblApellidos.TabIndex = 2;
            lblApellidos.Text = "Apellidos:";
            // 
            // lblCedula
            // 
            lblCedula.AutoSize = true;
            lblCedula.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblCedula.Location = new Point(52, 171);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(94, 20);
            lblCedula.TabIndex = 3;
            lblCedula.Text = "Cédula / ID:";
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblEspecialidad.Location = new Point(52, 215);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(103, 20);
            lblEspecialidad.TabIndex = 4;
            lblEspecialidad.Text = "Especialidad:";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblCorreo.Location = new Point(52, 259);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(61, 20);
            lblCorreo.TabIndex = 5;
            lblCorreo.Text = "Correo:";
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblContraseña.Location = new Point(52, 303);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(95, 20);
            lblContraseña.TabIndex = 6;
            lblContraseña.Text = "Contraseña:";
            // 
            // lblConfirmar
            // 
            lblConfirmar.AutoSize = true;
            lblConfirmar.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblConfirmar.Location = new Point(52, 347);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Size = new Size(87, 20);
            lblConfirmar.TabIndex = 7;
            lblConfirmar.Text = "Confirmar:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(52, 26);
            label1.Name = "label1";
            label1.Size = new Size(150, 28);
            label1.TabIndex = 0;
            label1.Text = "Crea tu cuenta";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.Linen;
            txtNombre.Location = new Point(170, 82);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(430, 27);
            txtNombre.TabIndex = 8;
            // 
            // txtApellidos
            // 
            txtApellidos.BackColor = Color.Linen;
            txtApellidos.Location = new Point(170, 124);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(430, 27);
            txtApellidos.TabIndex = 9;
            // 
            // txtCedula
            // 
            txtCedula.BackColor = Color.Linen;
            txtCedula.Location = new Point(170, 168);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(430, 27);
            txtCedula.TabIndex = 10;
            // 
            // txtEspecialidad
            // 
            txtEspecialidad.BackColor = Color.Linen;
            txtEspecialidad.Location = new Point(170, 212);
            txtEspecialidad.Name = "txtEspecialidad";
            txtEspecialidad.Size = new Size(430, 27);
            txtEspecialidad.TabIndex = 11;
            // 
            // txtCorreo
            // 
            txtCorreo.BackColor = Color.Linen;
            txtCorreo.Location = new Point(170, 256);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(430, 27);
            txtCorreo.TabIndex = 12;
            // 
            // txtContraseña
            // 
            txtContraseña.BackColor = Color.Linen;
            txtContraseña.Location = new Point(170, 300);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(430, 27);
            txtContraseña.TabIndex = 13;
            // 
            // txtConfirmar
            // 
            txtConfirmar.BackColor = Color.Linen;
            txtConfirmar.Location = new Point(170, 344);
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.Size = new Size(430, 27);
            txtConfirmar.TabIndex = 14;
            // 
            // btnCrearCuenta
            // 
            btnCrearCuenta.BackColor = Color.PeachPuff;
            btnCrearCuenta.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnCrearCuenta.Location = new Point(170, 394);
            btnCrearCuenta.Name = "btnCrearCuenta";
            btnCrearCuenta.Size = new Size(155, 29);
            btnCrearCuenta.TabIndex = 15;
            btnCrearCuenta.Text = "Crear Cuenta";
            btnCrearCuenta.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.PeachPuff;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(445, 394);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(155, 29);
            btnCancelar.TabIndex = 16;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // FormRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Sienna;
            ClientSize = new Size(670, 460);
            Controls.Add(btnCancelar);
            Controls.Add(btnCrearCuenta);
            Controls.Add(txtConfirmar);
            Controls.Add(txtContraseña);
            Controls.Add(txtCorreo);
            Controls.Add(txtEspecialidad);
            Controls.Add(txtCedula);
            Controls.Add(txtApellidos);
            Controls.Add(txtNombre);
            Controls.Add(lblConfirmar);
            Controls.Add(lblContraseña);
            Controls.Add(lblCorreo);
            Controls.Add(lblEspecialidad);
            Controls.Add(lblCedula);
            Controls.Add(lblApellidos);
            Controls.Add(lblNombre);
            Controls.Add(label1);
            Name = "FormRegistro";
            Text = "Registro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private Label lblApellidos;
        private Label lblCedula;
        private Label lblEspecialidad;
        private Label lblCorreo;
        private Label lblContraseña;
        private Label lblConfirmar;
        private Label label1;
        private TextBox txtNombre;
        private TextBox txtApellidos;
        private TextBox txtCedula;
        private TextBox txtEspecialidad;
        private TextBox txtCorreo;
        private TextBox txtContraseña;
        private TextBox txtConfirmar;
        private Button btnCrearCuenta;
        private Button btnCancelar;
    }
}
