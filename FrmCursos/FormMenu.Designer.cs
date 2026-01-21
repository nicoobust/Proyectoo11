namespace Presentacion
{
    partial class FormMenu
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
            btnEstudiante = new Button();
            btnInstructor = new Button();
            btnAdministrador = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(276, 94);
            label1.Name = "label1";
            label1.Size = new Size(250, 28);
            label1.TabIndex = 0;
            label1.Text = "Qué tipo de usuario eres?";
            // 
            // btnEstudiante
            // 
            btnEstudiante.BackColor = Color.NavajoWhite;
            btnEstudiante.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnEstudiante.Location = new Point(76, 235);
            btnEstudiante.Name = "btnEstudiante";
            btnEstudiante.Size = new Size(126, 75);
            btnEstudiante.TabIndex = 1;
            btnEstudiante.Text = "Estudiante";
            btnEstudiante.UseVisualStyleBackColor = false;
            // 
            // btnInstructor
            // 
            btnInstructor.BackColor = Color.NavajoWhite;
            btnInstructor.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnInstructor.Location = new Point(312, 235);
            btnInstructor.Name = "btnInstructor";
            btnInstructor.Size = new Size(137, 75);
            btnInstructor.TabIndex = 2;
            btnInstructor.Text = "Instructor";
            btnInstructor.UseVisualStyleBackColor = false;
            // 
            // btnAdministrador
            // 
            btnAdministrador.BackColor = Color.NavajoWhite;
            btnAdministrador.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAdministrador.Location = new Point(547, 235);
            btnAdministrador.Name = "btnAdministrador";
            btnAdministrador.Size = new Size(136, 75);
            btnAdministrador.TabIndex = 3;
            btnAdministrador.Text = "Administrador";
            btnAdministrador.UseVisualStyleBackColor = false;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Sienna;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAdministrador);
            Controls.Add(btnInstructor);
            Controls.Add(btnEstudiante);
            Controls.Add(label1);
            Name = "FormMenu";
            Text = "FormMenu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnEstudiante;
        private Button btnInstructor;
        private Button btnAdministrador;
    }
}