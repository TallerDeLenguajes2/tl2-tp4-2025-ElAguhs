using System.Collections.Generic;

namespace CadeteriaApp
{
    public class AccesoADatosCSV : IAccesoADatos
    {

        public Cadeteria CargarCadeteria(string ruta)
        {
            return Csv.CargarCadeteria(ruta);
        }


        public List<Cadete> CargarCadetes(string ruta)
        {
            return Csv.CargarCadetes(ruta);
        }


        public List<Pedido> CargarPedidos(string ruta)
        {
            return new List<Pedido>();
        }
    }
}
