using System.Text.Json;
using System.IO;
using System.Collections.Generic;

namespace CadeteriaApp 
{
    public class AccesoADatosCadetes
    {
        private string _rutaArchivo = "Cadetes.Json";
        public List<Cadete> Obtener()
        {
            List<Cadete>? listaCadetes = null; 
            if (File.Exists(_rutaArchivo))
            {
                string jsonString = File.ReadAllText(_rutaArchivo);
                listaCadetes = JsonSerializer.Deserialize<List<Cadete>>(jsonString);
            }
            
            return listaCadetes ?? new List<Cadete>(); 
        }
    }
}