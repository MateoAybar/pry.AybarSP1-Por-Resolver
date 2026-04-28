using System;

namespace pry.AybarSP1
{
    public class Medico
    {
        public int Matricula { get; set; }
        public string Nombre { get; set; }
        public int CodigoEspecialidad { get; set; }

        public Medico()
        {
        }

        public Medico(int matricula, string nombre, int codigoEspecialidad)
        {
            this.Matricula = matricula;
            this.Nombre = nombre;
            this.CodigoEspecialidad = codigoEspecialidad;
        }
    }
}
