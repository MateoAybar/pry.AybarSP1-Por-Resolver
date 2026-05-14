using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace pry.AybarSP1
{
    internal class Gestion
    {
        public class Especialidad
        {
            public int Codigo { get; set; }
            public string Nombre { get; set; }
            public Especialidad(int cod, string nom) { Codigo = cod; Nombre = nom; }
            public override string ToString() => Nombre; // nombres en el comboBox
        }

        // Clase para representar al Médico
        public class Medico
        {
            public int Matricula { get; set; }
            public string Nombre { get; set; }
            public int CodigoEspecialidad { get; set; }
            public Medico(int mat, string nom, int codEsp) { Matricula = mat; Nombre = nom; CodigoEspecialidad = codEsp; }
        }

        // Clase para persistencia de datos
        public static class GestionMedico
        {
            public static List<Especialidad> Especialidades = new List<Especialidad>();
            public static List<Medico> Medicos = new List<Medico>();
        }
    }
}
