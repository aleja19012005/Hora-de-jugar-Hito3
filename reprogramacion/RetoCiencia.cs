using System;

namespace reprogramacion
{
    public class RetoCiencia : RetoCultural
    {
        private int pistasDisponibles;

        public RetoCiencia(string codigo, string categoria, string pregunta, int puntosBase, int pistasDisponibles)
            : base(codigo, categoria, pregunta, puntosBase)
        {
            this.pistasDisponibles = pistasDisponibles;
        }

        public int PistasDisponibles { get { return pistasDisponibles; } }

        public override string ObtenerArea()
        {
            return "Ciencia";
        }

        public override int CalcularPuntaje()
        {
            return (puntosBase * 2) - pistasDisponibles;
        }

        public override string ALinea()
        {
            return "Ciencia;" + codigo + ";" + categoria + ";" + pregunta + ";" + puntosBase + ";" + pistasDisponibles;
        }
    }
}