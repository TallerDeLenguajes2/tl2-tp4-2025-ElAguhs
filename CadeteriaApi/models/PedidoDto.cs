namespace CadeteriaApi.Models
{
    public class PedidoDto
    {
        public int Nro { get; set; }
        public string Obs { get; set; } = "";
        public int Estado { get; set; }            // usarás (int)p.GetEstado()
        public int? CadeteId { get; set; }         // p.GetCadeteAsignado()?.GetId()
        public string ClienteNombre { get; set; } = "";
        public string ClienteDireccion { get; set; } = "";
        public string ClienteTelefono { get; set; } = "";
        public string ClienteDatosRef { get; set; } = "";
    }
}
