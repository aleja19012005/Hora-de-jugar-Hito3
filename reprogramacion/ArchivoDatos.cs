using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace reprogramacion
{
    public static class ArchivoDatos
    {
        private const string RUTA = "retos_hora_de_jugar.txt";

        public static void Guardar()
        {
            List<string> lineas = new List<string>();
            RetoCultural[] arreglo = Datos.mazoRetos.ToArray();
            for (int i = arreglo.Length - 1; i >= 0; i--)
            {
                lineas.Add(arreglo[i].ALinea());
            }

            try
            {
                File.WriteAllLines(RUTA, lineas);
            }
            catch (IOException ex)
            {
                MessageBox.Show("No se pudo guardar el archivo: " + ex.Message, "Error de archivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void Cargar()
        {
            if (!File.Exists(RUTA)) return;

            Datos.mazoRetos.Clear();
            try
            {
                foreach (string linea in File.ReadAllLines(RUTA))
                {
                    if (string.IsNullOrWhiteSpace(linea)) continue;
                    string[] p = linea.Split(';');
                    try
                    {
                        if (p[0] == "Historia" && p.Length >= 6)
                        {
                            int pts = int.Parse(p[4]);
                            bool dificil = bool.Parse(p[5]);
                            Datos.mazoRetos.Push(new RetoHistoria(p[1], p[2], p[3], pts, dificil));
                        }
                        else if (p[0] == "Ciencia" && p.Length >= 6)
                        {
                            int pts = int.Parse(p[4]);
                            int pistas = int.Parse(p[5]);
                            Datos.mazoRetos.Push(new RetoCiencia(p[1], p[2], p[3], pts, pistas));
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer el archivo: " + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}