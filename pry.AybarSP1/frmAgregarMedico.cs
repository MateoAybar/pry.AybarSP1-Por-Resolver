using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static pry.AybarSP1.Gestion;

namespace pry.AybarSP1
{
    public partial class frmAgregarMedico : Form
    {
        public frmAgregarMedico()
        {
            InitializeComponent();
        }

        private void frmAgregarMedico_Load(object sender, EventArgs e)
        {
            ActualizarCombo();
        }
        private void ActualizarCombo()
        {
            comboBox1.DataSource = null;
            comboBox1.DataSource = GestionMedico.Especialidades;
            comboBox1.DisplayMember = "Nombre";
        }

        private void btnAgregarM_Click(object sender, EventArgs e)
        {
            if (!ValidarMedico()) return;

            int matricula = int.Parse(txtMatricula.Text);
            string nombre = txtNombreM.Text.Trim();
            Especialidad esp = (Especialidad)comboBox1.SelectedItem;

            if (GestionMedico.Medicos.Any(m => m.Matricula == matricula))
            {
                MessageBox.Show("La matrícula ya existe.", "Error");
                return;
            }

            GestionMedico.Medicos.Add(new Medico(matricula, nombre, esp.Codigo));
            LimpiarCamposMedico();
            MessageBox.Show("Médico agregado con éxito.");
        }

        private bool ValidarMedico()
        {
            if (!int.TryParse(txtMatricula.Text, out _) || string.IsNullOrWhiteSpace(txtNombreM.Text) || comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Complete todos los campos correctamente.", "Error");
                return false;
            }
            return true;
        }

        private void LimpiarCamposMedico()
        {
            txtMatricula.Clear();
            txtNombreM.Clear();
            comboBox1.SelectedIndex = -1;
        }

        private void bntVolver_Click(object sender, EventArgs e)
        {
            frmPrincipal ventanaPrincipal = new frmPrincipal();


            ventanaPrincipal.Show();

            this.Hide();
        }

        private void btnAgregarM_Click_1(object sender, EventArgs e)
        {
            if (!ValidarMedico()) return;

            int matricula = int.Parse(txtMatricula.Text);
            string nombre = txtNombreM.Text.Trim();
            Especialidad esp = (Especialidad)comboBox1.SelectedItem;

            if (GestionMedico.Medicos.Any(m => m.Matricula == matricula))
            {
                MessageBox.Show("La matrícula ya existe.", "Error");
                return;
            }

            GestionMedico.Medicos.Add(new Medico(matricula, nombre, esp.Codigo));
            LimpiarCamposMedico();
            MessageBox.Show("Médico agregado con éxito.");

        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsSeparator(e.KeyChar))
            {
                e.Handled = true; 
                MessageBox.Show("En este campo solo se permiten letras.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}