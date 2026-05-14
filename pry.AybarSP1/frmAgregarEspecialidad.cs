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
    public partial class frmAgregarEspecialidad : Form
    {
        public frmAgregarEspecialidad()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarEspecialidad()) return;

            int codigo = int.Parse(txtCodigoE.Text);
            string nombre = txtNombreE.Text.Trim();

            // Validación para que no tenga el mismo código que otra especialidad
            if (GestionMedico.Especialidades.Any(esp => esp.Codigo == codigo))
            {
                MessageBox.Show("El código de especialidad ya existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCodigoE.Focus();
                return;
            }

            GestionMedico.Especialidades.Add(new Especialidad(codigo, nombre));
            LimpiarCamposEspecialidad();
            MessageBox.Show("Especialidad agregada correctamente.", "Éxito");
        }

        private bool ValidarEspecialidad()
        {
            if (string.IsNullOrWhiteSpace(txtCodigoE.Text) || !int.TryParse(txtCodigoE.Text, out _))
            {
                MessageBox.Show("Ingrese un código numérico válido.", "Error");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtNombreE.Text))
            {
                MessageBox.Show("Ingrese el nombre de la especialidad.", "Error");
                return false;
            }
            return true;
        }

        private void LimpiarCamposEspecialidad()
        {
            txtCodigoE.Clear();
            txtNombreE.Clear();
            txtCodigoE.Focus();
        }

        private void bntVolver_Click(object sender, EventArgs e)
        {
            frmPrincipal ventanaPrincipal = new frmPrincipal();


            ventanaPrincipal.Show();

            this.Hide();
        }

        private void frmAgregarEspecialidad_Load(object sender, EventArgs e)
        {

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
