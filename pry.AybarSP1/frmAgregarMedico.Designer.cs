namespace pry.AybarSP1
{
    partial class frmAgregarMedico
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
            this.grbMedico = new System.Windows.Forms.GroupBox();
            this.lblEspecialdad = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.lblNombreM = new System.Windows.Forms.Label();
            this.lblMatricula = new System.Windows.Forms.Label();
            this.txtNombreM = new System.Windows.Forms.TextBox();
            this.txtMatricula = new System.Windows.Forms.TextBox();
            this.btnAgregarM = new System.Windows.Forms.Button();
            this.bntVolver = new System.Windows.Forms.Button();
            this.grbMedico.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbMedico
            // 
            this.grbMedico.Controls.Add(this.lblEspecialdad);
            this.grbMedico.Controls.Add(this.comboBox1);
            this.grbMedico.Controls.Add(this.lblNombreM);
            this.grbMedico.Controls.Add(this.lblMatricula);
            this.grbMedico.Controls.Add(this.txtNombreM);
            this.grbMedico.Controls.Add(this.txtMatricula);
            this.grbMedico.Controls.Add(this.btnAgregarM);
            this.grbMedico.Location = new System.Drawing.Point(15, 21);
            this.grbMedico.Name = "grbMedico";
            this.grbMedico.Size = new System.Drawing.Size(323, 193);
            this.grbMedico.TabIndex = 2;
            this.grbMedico.TabStop = false;
            this.grbMedico.Text = "Medico";
            // 
            // lblEspecialdad
            // 
            this.lblEspecialdad.AutoSize = true;
            this.lblEspecialdad.Location = new System.Drawing.Point(6, 113);
            this.lblEspecialdad.Name = "lblEspecialdad";
            this.lblEspecialdad.Size = new System.Drawing.Size(73, 39);
            this.lblEspecialdad.TabIndex = 8;
            this.lblEspecialdad.Text = "Especialidad :\r\n\r\n\r\n";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(81, 110);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(236, 21);
            this.comboBox1.TabIndex = 2;
            // 
            // lblNombreM
            // 
            this.lblNombreM.AutoSize = true;
            this.lblNombreM.Location = new System.Drawing.Point(6, 39);
            this.lblNombreM.Name = "lblNombreM";
            this.lblNombreM.Size = new System.Drawing.Size(107, 13);
            this.lblNombreM.TabIndex = 7;
            this.lblNombreM.Text = "Nombre Del Medico :\r\n";
            // 
            // lblMatricula
            // 
            this.lblMatricula.AutoSize = true;
            this.lblMatricula.Location = new System.Drawing.Point(6, 78);
            this.lblMatricula.Name = "lblMatricula";
            this.lblMatricula.Size = new System.Drawing.Size(56, 26);
            this.lblMatricula.TabIndex = 5;
            this.lblMatricula.Text = "Matricula :\r\n\r\n";
            // 
            // txtNombreM
            // 
            this.txtNombreM.Location = new System.Drawing.Point(141, 36);
            this.txtNombreM.Name = "txtNombreM";
            this.txtNombreM.Size = new System.Drawing.Size(176, 20);
            this.txtNombreM.TabIndex = 6;
            // 
            // txtMatricula
            // 
            this.txtMatricula.Location = new System.Drawing.Point(81, 72);
            this.txtMatricula.Name = "txtMatricula";
            this.txtMatricula.Size = new System.Drawing.Size(236, 20);
            this.txtMatricula.TabIndex = 5;
            // 
            // btnAgregarM
            // 
            this.btnAgregarM.Location = new System.Drawing.Point(75, 151);
            this.btnAgregarM.Name = "btnAgregarM";
            this.btnAgregarM.Size = new System.Drawing.Size(189, 36);
            this.btnAgregarM.TabIndex = 5;
            this.btnAgregarM.Text = "Agregar Meidco\r\n";
            this.btnAgregarM.UseVisualStyleBackColor = true;
            this.btnAgregarM.Click += new System.EventHandler(this.btnAgregarM_Click_1);
            // 
            // bntVolver
            // 
            this.bntVolver.Location = new System.Drawing.Point(266, 220);
            this.bntVolver.Name = "bntVolver";
            this.bntVolver.Size = new System.Drawing.Size(75, 23);
            this.bntVolver.TabIndex = 5;
            this.bntVolver.Text = "volver";
            this.bntVolver.UseVisualStyleBackColor = true;
            this.bntVolver.Click += new System.EventHandler(this.bntVolver_Click);
            // 
            // frmAgregarMedico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(353, 252);
            this.Controls.Add(this.bntVolver);
            this.Controls.Add(this.grbMedico);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAgregarMedico";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Agregar Medico";
            this.Load += new System.EventHandler(this.frmAgregarMedico_Load);
            this.grbMedico.ResumeLayout(false);
            this.grbMedico.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbMedico;
        private System.Windows.Forms.Label lblEspecialdad;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label lblNombreM;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.TextBox txtNombreM;
        private System.Windows.Forms.TextBox txtMatricula;
        private System.Windows.Forms.Button btnAgregarM;
        private System.Windows.Forms.Button bntVolver;
    }
}