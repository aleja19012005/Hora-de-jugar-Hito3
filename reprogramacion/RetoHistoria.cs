using System;

namespace reprogramacion
{
    public class RetoHistoria : RetoCultural
    {
        private bool esNivelDificil;

        public RetoHistoria(string codigo, string categoria, string pregunta, int puntosBase, bool esNivelDificil)
            : base(codigo, categoria, pregunta, puntosBase)
        {
            this.esNivelDificil = esNivelDificil;
        }

        public bool EsNivelDificil { get { return esNivelDificil; } }

        public override string ObtenerArea()
        {
            return "Historia";
        }

        public override int CalcularPuntaje()
        {
            if (esNivelDificil)
                return puntosBase + 5;
            return puntosBase;
        }

        public override string ALinea()
        {
            return "Historia;" + codigo + ";" + categoria + ";" + pregunta + ";" + puntosBase + ";" + esNivelDificil;
        }
    }
}