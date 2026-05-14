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
    public partial class frmListadoMedicos : Form
    {
        public frmListadoMedicos()
        {
            InitializeComponent();
        }

        private void frmListadoMedicos_Load(object sender, EventArgs e)
        {
            cmbLista.DataSource = null;
            cmbLista.DataSource = GestionMedico.Especialidades;
            cmbLista.DisplayMember = "Nombre";
            cmbLista.SelectedIndex = -1;
        }
        
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 1. Limpieza total antes de empezar
            dgvLista.Rows.Clear();
            dgvLista.Columns.Clear();

            if (cmbLista.SelectedItem == null) return;

            // 2. Obtener especialidad seleccionada
            Especialidad seleccionada = (Especialidad)cmbLista.SelectedItem;
            int idBusqueda = seleccionada.Codigo;

            // 3. Filtrar
            var filtrados = GestionMedico.Medicos
                .Where(m => m.CodigoEspecialidad == idBusqueda)
                .ToList();

            // --- PRUEBA DE DIAGNÓSTICO ---
            // Si la grilla sigue vacía, esto nos dirá por qué
            if (filtrados.Count == 0)
            {
                MessageBox.Show($"Buscando Código: {idBusqueda}. Total médicos en memoria: {GestionMedico.Medicos.Count}. No se encontraron coincidencias.");
                return;
            }

            // 4. Configurar columnas manualmente
            dgvLista.Columns.Add("colMat", "Matrícula");
            dgvLista.Columns.Add("colNom", "Nombre del Médico");

            // 5. Cargar las filas una por una
            foreach (var medico in filtrados)
            {
                dgvLista.Rows.Add(medico.Matricula, medico.Nombre);
            }
        }

        private void ConfigurarGrilla()
        {
            dgvLista.Rows.Clear();
            dgvLista.Columns.Clear();
            dgvLista.Columns.Add("Mat", "Matrícula");
            dgvLista.Columns.Add("Nom", "Nombre del Médico");
        }


        private void bntVolver_Click(object sender, EventArgs e)
        {
            frmPrincipal ventanaPrincipal = new frmPrincipal();


            ventanaPrincipal.Show();

            this.Hide();
        }

        private void cmbLista_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dvgLista_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            // Verificamos cuántos médicos hay en total en la memoria global
            int totalEnMemoria = GestionMedico.Medicos.Count;

            if (totalEnMemoria == 0)
            {
                MessageBox.Show("La lista global está vacía. Cargá médicos primero.");
                return;
            }

            if (cmbLista.SelectedItem == null)
            {
                MessageBox.Show("Seleccioná una especialidad para filtrar.");
                return;
            }

            Especialidad seleccionada = (Especialidad)cmbLista.SelectedItem;

            // Filtrado
            var filtrados = GestionMedico.Medicos
                .Where(m => m.CodigoEspecialidad == seleccionada.Codigo)
                .ToList();

            // Mostrar en la grilla
            dgvLista.Rows.Clear();

            if (dgvLista.Columns.Count == 0)
            {
                dgvLista.Columns.Add("Mat", "Matrícula");
                dgvLista.Columns.Add("Nom", "Nombre");
            }

            foreach (var m in filtrados)
            {
                dgvLista.Rows.Add(m.Matricula, m.Nombre);
            }

            MessageBox.Show($"Se encontraron {filtrados.Count} médicos.");
        }

        
    }
}
