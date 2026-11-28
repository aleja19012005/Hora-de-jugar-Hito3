using System;

namespace reprogramacion
{
    public static class Validador
    {
        public static bool TextoNoVacio(string texto)
        {
            return !string.IsNullOrWhiteSpace(texto);
        }

        public static bool SoloLetras(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return false;
            foreach (char c in texto.Trim())
            {
                if (!char.IsLetter(c) && c != ' ') return false;
            }
            return true;
        }

        public static bool EnteroEnRango(string texto, int min, int max, out int valor)
        {
            return int.TryParse(texto.Trim(), out valor) && valor >= min && valor <= max;
        }

        public static bool CodigoRetoValido(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo)) return false;
            string c = codigo.Trim().ToUpper();
            if (c.Length != 6 || !c.StartsWith("HJ-")) return false;
            int numero;
            return int.TryParse(c.Substring(3), out numero);
        }
    }
}