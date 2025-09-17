
using System.Collections.Generic;

namespace CadeteriaApi.Models
{
    public class InformeDto
    {
        public int Total { get; set; }
        public int Pendientes { get; set; }
        public int Asignados { get; set; }
        public int Entregados { get; set; }
        public int Cancelados { get; set; }
        public double TasaEntrega { get; set; }
        public string CadeteTop { get; set; } = "";
        public int MaxEntregas { get; set; }
        public int TotalAPagar { get; set; }
        public List<InformeCadeteDto> PorCadete { get; set; } = new();
    }

    public class InformeCadeteDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public int Pend { get; set; }
        public int Asig { get; set; }
        public int Ent { get; set; }
        public int Canc { get; set; }
        public int Jornal { get; set; }
    }


    public class PedidoAltaDto
    {
        public int Nro { get; set; }
        public string ClienteNombre { get; set; } = "";
        public string ClienteDireccion { get; set; } = "";
        public string ClienteTelefono { get; set; } = "";
        public string ClienteDatosRef { get; set; } = "";
        public string Obs { get; set; } = "";
    }
}
