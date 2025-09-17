using System.Collections.Generic;

namespace CadeteriaApp
{
    public interface IAccesoADatos
    {
        Cadeteria CargarCadeteria(string ruta);
        List<Cadete> CargarCadetes(string ruta);
        List<Pedido> CargarPedidos(string ruta); 
    }
}
