using System.Text.Json;
using System.IO;
using System.Collections.Generic;

namespace CadeteriaApp 
{
    public class AccesoADatosPedidos
    {
        private string _rutaArchivo = "Pedidos.Json";
        public List<Pedido> Obtener()
        {
            List<Pedido>? listaPedidos = null; 
            if (File.Exists(_rutaArchivo))
            {
                string jsonString = File.ReadAllText(_rutaArchivo);
                listaPedidos = JsonSerializer.Deserialize<List<Pedido>>(jsonString);
            }
            
            return listaPedidos ?? new List<Pedido>(); 
        }

        public void Guardar(List<Pedido> pedidos)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(pedidos, options);
            File.WriteAllText(_rutaArchivo, jsonString);
        }
    }
}