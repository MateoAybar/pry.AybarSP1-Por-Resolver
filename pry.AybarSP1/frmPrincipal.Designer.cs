namespace pry.AybarSP1
{
    partial class frmPrincipal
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
            this.btnAgregarEspecialidad = new System.Windows.Forms.Button();
            this.AgregarMedico = new System.Windows.Forms.Button();
            this.BuscarMedico = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnAgregarEspecialidad
            // 
            this.btnAgregarEspecialidad.Location = new System.Drawing.Point(27, 42);
            this.btnAgregarEspecialidad.Name = "btnAgregarEspecialidad";
            this.btnAgregarEspecialidad.Size = new System.Drawing.Size(182, 50);
            this.btnAgregarEspecialidad.TabIndex = 0;
            this.btnAgregarEspecialidad.Text = "Agregar Especialidad";
            this.btnAgregarEspecialidad.UseVisualStyleBackColor = true;
            this.btnAgregarEspecialidad.Click += new System.EventHandler(this.btnAgregarEspecialidad_Click);
            // 
            // AgregarMedico
            // 
            this.AgregarMedico.Location = new System.Drawing.Point(27, 129);
            this.AgregarMedico.Name = "AgregarMedico";
            this.AgregarMedico.Size = new System.Drawing.Size(182, 50);
            this.AgregarMedico.TabIndex = 1;
            this.AgregarMedico.Text = "Agregar Medico";
            this.AgregarMedico.UseVisualStyleBackColor = true;
            this.AgregarMedico.Click += new System.EventHandler(this.AgregarMedico_Click);
            // 
            // BuscarMedico
            // 
            this.BuscarMedico.Location = new System.Drawing.Point(27, 223);
            this.BuscarMedico.Name = "BuscarMedico";
            this.BuscarMedico.Size = new System.Drawing.Size(182, 50);
            this.BuscarMedico.TabIndex = 2;
            this.BuscarMedico.Text = "Buscar Medico";
            this.BuscarMedico.UseVisualStyleBackColor = true;
            this.BuscarMedico.Click += new System.EventHandler(this.BuscarMedico_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(122, 416);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(87, 22);
            this.btnSalir.TabIndex = 3;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(232, 450);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.BuscarMedico);
            this.Controls.Add(this.AgregarMedico);
            this.Controls.Add(this.btnAgregarEspecialidad);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "...";
            this.Load += new System.EventHandler(this.frmPrincipal_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnAgregarEspecialidad;
        private System.Windows.Forms.Button AgregarMedico;
        private System.Windows.Forms.Button BuscarMedico;
        private System.Windows.Forms.Button btnSalir;
    }
}