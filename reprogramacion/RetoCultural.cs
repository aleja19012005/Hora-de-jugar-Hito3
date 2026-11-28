using System;

namespace reprogramacion
{
    public class RetoCultural
    {
        protected string codigo;
        protected string categoria;
        protected string pregunta;
        protected int puntosBase;

        public RetoCultural(string codigo, string categoria, string pregunta, int puntosBase)
        {
            this.codigo = codigo;
            this.categoria = categoria;
            this.pregunta = pregunta;
            this.puntosBase = puntosBase;
        }

        public string Codigo { get { return codigo; } }
        public string Categoria { get { return categoria; } }
        public string Pregunta { get { return pregunta; } }
        public int PuntosBase { get { return puntosBase; } }

        public virtual string ObtenerArea()
        {
            return "General";
        }

        public virtual int CalcularPuntaje()
        {
            return puntosBase;
        }

        public virtual string ALinea()
        {
            return "General;" + codigo + ";" + categoria + ";" + pregunta + ";" + puntosBase;
        }

        public override string ToString()
        {
            return "[" + ObtenerArea() + " - " + codigo + "] (" + categoria + ") " + pregunta + " -> Vale: " + CalcularPuntaje() + " pts";
        }
    }
}