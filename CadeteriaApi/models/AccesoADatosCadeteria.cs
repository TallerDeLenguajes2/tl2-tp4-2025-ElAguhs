using System.Text.Json;
using System.IO;

namespace CadeteriaApp 
{
    public class AccesoADatosCadeteria
    {
        private string _rutaArchivo = "Cadeteria.Json";
        public Cadeteria Obtener()
        {
            Cadeteria? cadeteria = null; 
            if (File.Exists(_rutaArchivo))
            {
                string jsonString = File.ReadAllText(_rutaArchivo);
                cadeteria = JsonSerializer.Deserialize<Cadeteria>(jsonString);
            }
           
           
            return cadeteria ?? new Cadeteria("Mi Cadeteria", "123456"); 
        }
    }
}