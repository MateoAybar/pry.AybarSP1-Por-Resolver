using System;

namespace pry.AybarSP1
{
    public class Especialidad
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; }

        public Especialidad()
        {
        }

        public Especialidad(int codigo, string nombre)
        {
            this.Codigo = codigo;
            this.Nombre = nombre;
        }

        public override string ToString()
        {
            return this.Nombre;
        }
    }
}
