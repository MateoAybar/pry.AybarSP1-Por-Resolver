namespace pry.AybarSP1
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            this.grpEspecialidades = new System.Windows.Forms.GroupBox();
            this.txtNombreE = new System.Windows.Forms.TextBox();
            this.lblNombreE = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.lblCodigoE = new System.Windows.Forms.Label();
            this.txtCodigoE = new System.Windows.Forms.TextBox();
            this.grbMedico = new System.Windows.Forms.GroupBox();
            this.lblEspecialdad = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.lblNombreM = new System.Windows.Forms.Label();
            this.lblMatricula = new System.Windows.Forms.Label();
            this.txtNombreM = new System.Windows.Forms.TextBox();
            this.txtMatricula = new System.Windows.Forms.TextBox();
            this.btnAgregarM = new System.Windows.Forms.Button();
            this.grbConsulta = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.grpEspecialidades.SuspendLayout();
            this.grbMedico.SuspendLayout();
            this.grbConsulta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // grpEspecialidades
            // 
            this.grpEspecialidades.Controls.Add(this.txtNombreE);
            this.grpEspecialidades.Controls.Add(this.lblNombreE);
            this.grpEspecialidades.Controls.Add(this.btnAgregar);
            this.grpEspecialidades.Controls.Add(this.lblCodigoE);
            this.grpEspecialidades.Controls.Add(this.txtCodigoE);
            this.grpEspecialidades.Location = new System.Drawing.Point(24, 25);
            this.grpEspecialidades.Name = "grpEspecialidades";
            this.grpEspecialidades.Size = new System.Drawing.Size(323, 193);
            this.grpEspecialidades.TabIndex = 0;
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
            // grbMedico
            // 
            this.grbMedico.Controls.Add(this.lblEspecialdad);
            this.grbMedico.Controls.Add(this.comboBox1);
            this.grbMedico.Controls.Add(this.lblNombreM);
            this.grbMedico.Controls.Add(this.lblMatricula);
            this.grbMedico.Controls.Add(this.txtNombreM);
            this.grbMedico.Controls.Add(this.txtMatricula);
            this.grbMedico.Controls.Add(this.btnAgregarM);
            this.grbMedico.Location = new System.Drawing.Point(24, 230);
            this.grbMedico.Name = "grbMedico";
            this.grbMedico.Size = new System.Drawing.Size(323, 193);
            this.grbMedico.TabIndex = 1;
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
            this.txtMatricula.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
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
            // grbConsulta
            // 
            this.grbConsulta.Controls.Add(this.dataGridView1);
            this.grbConsulta.Controls.Add(this.comboBox2);
            this.grbConsulta.Location = new System.Drawing.Point(366, 25);
            this.grbConsulta.Name = "grbConsulta";
            this.grbConsulta.Size = new System.Drawing.Size(323, 398);
            this.grbConsulta.TabIndex = 2;
            this.grbConsulta.TabStop = false;
            this.grbConsulta.Text = "Consulta Por Especialidad";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 69);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(311, 311);
            this.dataGridView1.TabIndex = 10;
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(46, 32);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(236, 21);
            this.comboBox2.TabIndex = 9;
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(701, 423);
            this.Controls.Add(this.grbConsulta);
            this.Controls.Add(this.grbMedico);
            this.Controls.Add(this.grpEspecialidades);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Medicos";
            this.Load += new System.EventHandler(this.frmPrincipal_Load);
            this.grpEspecialidades.ResumeLayout(false);
            this.grpEspecialidades.PerformLayout();
            this.grbMedico.ResumeLayout(false);
            this.grbMedico.PerformLayout();
            this.grbConsulta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpEspecialidades;
        private System.Windows.Forms.TextBox txtNombreE;
        private System.Windows.Forms.Label lblNombreE;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Label lblCodigoE;
        private System.Windows.Forms.TextBox txtCodigoE;
        private System.Windows.Forms.GroupBox grbMedico;
        private System.Windows.Forms.Label lblNombreM;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.TextBox txtNombreM;
        private System.Windows.Forms.TextBox txtMatricula;
        private System.Windows.Forms.Button btnAgregarM;
        private System.Windows.Forms.Label lblEspecialdad;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.GroupBox grbConsulta;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox comboBox2;
    }
}

