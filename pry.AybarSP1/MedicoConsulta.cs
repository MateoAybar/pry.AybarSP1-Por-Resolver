using System;

namespace pry.AybarSP1
{
    public class MedicoConsulta
    {
        public int Matricula { get; set; }
        public string Nombre { get; set; }

        public MedicoConsulta()
        {
        }

        public MedicoConsulta(int matricula, string nombre)
        {
            this.Matricula = matricula;
            this.Nombre = nombre;
        }
    }
}
