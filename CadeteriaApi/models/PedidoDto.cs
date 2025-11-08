namespace CadeteriaApp 
{
    public class PedidoDto
    {
        public int Nro { get; set; }
        public string Observacion { get; set; } = string.Empty; 
        public string ClienteNombre { get; set; } = string.Empty; 
        public string Estado { get; set; } = string.Empty; 
    }

    public class PedidoDtoIn
    {
        public string Observacion { get; set; } = string.Empty; 
        public string ClienteNombre { get; set; } = string.Empty; 
        public string ClienteDireccion { get; set; } = string.Empty; 
        public string ClienteTelefono { get; set; } = string.Empty; 
        public string DatosReferenciaDireccion { get; set; } = string.Empty; 
    }
}