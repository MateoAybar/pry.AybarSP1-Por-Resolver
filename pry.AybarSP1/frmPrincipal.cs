using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pry.AybarSP1
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregarEspecialidad_Click(object sender, EventArgs e)
        {
            frmAgregarEspecialidad ventanaPrincipal = new frmAgregarEspecialidad();


            ventanaPrincipal.Show();

            this.Hide();
        }

        private void AgregarMedico_Click(object sender, EventArgs e)
        {
            frmAgregarMedico ventanaPrincipal = new frmAgregarMedico();


            ventanaPrincipal.Show();

            this.Hide();
        }

        private void BuscarMedico_Click(object sender, EventArgs e)
        {
            frmListadoMedicos ventanaPrincipal = new frmListadoMedicos();
            


            ventanaPrincipal.Show();

            this.Hide();
        }
    }
}
