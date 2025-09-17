using System;
using System.IO;
using System.Collections.Generic;

namespace CadeteriaApp
{
    public static class Csv
    {
        private static bool LineaVacia(string s)
        {
            if (s == null) return true;
            if (s.Trim() == "") return true;
            return false;
        }

        private static string[] Partir(string linea)
        {
            if (linea.IndexOf(';') >= 0)
            {
                return linea.Split(';');
            }
            else
            {
                return linea.Split(',');
            }
        }

        public static Cadeteria CargarCadeteria(string rutaCsv)
        {
            
            StreamReader sr = new StreamReader(rutaCsv);

            
            string header = sr.ReadLine();

            
            string linea = sr.ReadLine();
            while (linea != null && LineaVacia(linea))
            {
                linea = sr.ReadLine();
            }

            Cadeteria cad;
            if (linea != null)
            {
                string[] cols = Partir(linea);
                string nombre = cols[0].Trim();
                string telefono = cols[1].Trim();
                cad = new Cadeteria(nombre, telefono);
            }
            else
            {
                cad = new Cadeteria("SIN_NOMBRE", "SIN_TEL");
            }

            
            sr.Close();

            return cad;
        }

        public static List<Cadete> CargarCadetes(string rutaCsv)
        {
            List<Cadete> lista = new List<Cadete>();

            StreamReader sr = new StreamReader(rutaCsv);

            
            string header = sr.ReadLine();

            string linea = sr.ReadLine();
            while (linea != null)
            {
                if (!LineaVacia(linea))
                {
                    string[] cols = Partir(linea);

                    int id = Convert.ToInt32(cols[0].Trim());
                    string nombre = cols[1].Trim();
                    string direccion = cols[2].Trim();
                    string telefono = cols[3].Trim();

                    Cadete c = new Cadete(id, nombre, direccion, telefono);
                    lista.Add(c);
                }

                linea = sr.ReadLine();
            }

            sr.Close();

            return lista;
        }
    }
}
