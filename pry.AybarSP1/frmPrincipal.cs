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
        private List<Especialidad> especialidades = new List<Especialidad>();
        private List<Medico> medicos = new List<Medico>();

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            btnAgregar.Click += BtnAgregar_Click;
            btnAgregarM.Click += BtnAgregarM_Click;
            comboBox2.SelectedIndexChanged += ComboBox2_SelectedIndexChanged;
        }

        // ==================== ESPECIALIDADES ====================

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarEspecialidad())
                return;

            int codigo = int.Parse(txtCodigoE.Text);
            string nombre = textBox2.Text.Trim();

            // Verificar que el código no esté repetido
            if (especialidades.Any(esp => esp.Codigo == codigo))
            {
                MessageBox.Show("El código de especialidad ya existe. Ingrese un código diferente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCodigoE.Focus();
                return;
            }

            // Agregar especialidad
            especialidades.Add(new Especialidad(codigo, nombre));
            ActualizarComboBoxEspecialidades();
            LimpiarCamposEspecialidad();
            MessageBox.Show("Especialidad agregada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool ValidarEspecialidad()
        {
            if (string.IsNullOrWhiteSpace(txtCodigoE.Text))
            {
                MessageBox.Show("Debe ingresar el código de la especialidad.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCodigoE.Focus();
                return false;
            }

            if (!int.TryParse(txtCodigoE.Text, out _))
            {
                MessageBox.Show("El código de la especialidad debe ser un número.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCodigoE.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Debe ingresar el nombre de la especialidad.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCamposEspecialidad()
        {
            txtCodigoE.Clear();
            textBox2.Clear();
            txtCodigoE.Focus();
        }

        // ==================== MÉDICOS ====================

        private void BtnAgregarM_Click(object sender, EventArgs e)
        {
            if (!ValidarMedico())
                return;

            int matricula = int.Parse(textBox3.Text);
            string nombre = textBox1.Text.Trim();
            Especialidad especialidadSeleccionada = (Especialidad)comboBox1.SelectedItem;

            if (especialidadSeleccionada == null)
            {
                MessageBox.Show("Debe seleccionar una especialidad.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                comboBox1.Focus();
                return;
            }

            // Verificar que la matrícula no esté repetida
            if (medicos.Any(m => m.Matricula == matricula))
            {
                MessageBox.Show("La matrícula del médico ya existe. Ingrese una matrícula diferente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return;
            }

            // Agregar médico
            medicos.Add(new Medico(matricula, nombre, especialidadSeleccionada.Codigo));
            LimpiarCamposMedico();
            MessageBox.Show("Médico agregado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool ValidarMedico()
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Debe ingresar la matrícula del médico.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return false;
            }

            if (!int.TryParse(textBox3.Text, out _))
            {
                MessageBox.Show("La matrícula del médico debe ser un número.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del médico.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCamposMedico()
        {
            textBox3.Clear();
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            textBox3.Focus();
        }

        // ==================== CONSULTA ====================

        private void ActualizarComboBoxEspecialidades()
        {
            comboBox1.DataSource = null;
            comboBox1.DataSource = especialidades.ToList();

            comboBox2.DataSource = null;
            comboBox2.DataSource = especialidades.ToList();
        }

        private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null)
            {
                dataGridView1.DataSource = null;
                return;
            }

            Especialidad especialidadSeleccionada = (Especialidad)comboBox2.SelectedItem;
            var medicosPorEspecialidad = medicos
                .Where(m => m.CodigoEspecialidad == especialidadSeleccionada.Codigo)
                .Select(m => new { Matricula = m.Matricula, Nombre = m.Nombre })
                .ToList();

            dataGridView1.DataSource = medicosPorEspecialidad;
        }
    }
}
