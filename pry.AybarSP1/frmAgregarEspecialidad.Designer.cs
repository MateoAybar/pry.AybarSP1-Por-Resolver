namespace pry.AybarSP1
{
    partial class frmAgregarEspecialidad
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
            this.grpEspecialidades = new System.Windows.Forms.GroupBox();
            this.txtNombreE = new System.Windows.Forms.TextBox();
            this.lblNombreE = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.lblCodigoE = new System.Windows.Forms.Label();
            this.txtCodigoE = new System.Windows.Forms.TextBox();
            this.bntVolver = new System.Windows.Forms.Button();
            this.grpEspecialidades.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpEspecialidades
            // 
            this.grpEspecialidades.Controls.Add(this.txtNombreE);
            this.grpEspecialidades.Controls.Add(this.lblNombreE);
            this.grpEspecialidades.Controls.Add(this.btnAgregar);
            this.grpEspecialidades.Controls.Add(this.lblCodigoE);
            this.grpEspecialidades.Controls.Add(this.txtCodigoE);
            this.grpEspecialidades.Location = new System.Drawing.Point(15, 21);
            this.grpEspecialidades.Name = "grpEspecialidades";
            this.grpEspecialidades.Size = new System.Drawing.Size(323, 193);
            this.grpEspecialidades.TabIndex = 1;
            this.grpEspecialidades.TabStop = false;
            this.grpEspecialidades.Text = "Especialidades";
            // 
            // txtNombreE
            // 
            this.txtNombreE.Location = new System.Drawing.Point(128, 88);
            this.txtNombreE.Name = "txtNombreE";
            this.txtNombreE.Size = new System.Drawing.Size(189, 20);
            this.txtNombreE.TabIndex = 4;
            // 
            // lblNombreE
            // 
            this.lblNombreE.AutoSize = true;
            this.lblNombreE.Location = new System.Drawing.Point(19, 91);
            this.lblNombreE.Name = "lblNombreE";
            this.lblNombreE.Size = new System.Drawing.Size(107, 13);
            this.lblNombreE.TabIndex = 3;
            this.lblNombreE.Text = "Nombre Especialidad";
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(69, 151);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(189, 36);
            this.btnAgregar.TabIndex = 2;
            this.btnAgregar.Text = "Agregar Especialidad";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // lblCodigoE
            // 
            this.lblCodigoE.AutoSize = true;
            this.lblCodigoE.Location = new System.Drawing.Point(19, 46);
            this.lblCodigoE.Name = "lblCodigoE";
            this.lblCodigoE.Size = new System.Drawing.Size(103, 13);
            this.lblCodigoE.TabIndex = 1;
            this.lblCodigoE.Text = "Codigo Especialidad";
            // 
            // txtCodigoE
            // 
            this.txtCodigoE.Location = new System.Drawing.Point(128, 39);
            this.txtCodigoE.Name = "txtCodigoE";
            this.txtCodigoE.Size = new System.Drawing.Size(189, 20);
            this.txtCodigoE.TabIndex = 0;
            // 
            // bntVolver
            // 
            this.bntVolver.Location = new System.Drawing.Point(266, 231);
            this.bntVolver.Name = "bntVolver";
            this.bntVolver.Size = new System.Drawing.Size(75, 23);
            this.bntVolver.TabIndex = 5;
            this.bntVolver.Text = "volver";
            this.bntVolver.UseVisualStyleBackColor = true;
            this.bntVolver.Click += new System.EventHandler(this.bntVolver_Click);
            // 
            // frmAgregarEspecialidad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(353, 266);
            this.Controls.Add(this.bntVolver);
            this.Controls.Add(this.grpEspecialidades);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAgregarEspecialidad";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Agregar Especialidad";
            this.Load += new System.EventHandler(this.frmAgregarEspecialidad_Load);
            this.grpEspecialidades.ResumeLayout(false);
            this.grpEspecialidades.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpEspecialidades;
        private System.Windows.Forms.TextBox txtNombreE;
        private System.Windows.Forms.Label lblNombreE;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Label lblCodigoE;
        private System.Windows.Forms.TextBox txtCodigoE;
        private System.Windows.Forms.Button bntVolver;
    }
}