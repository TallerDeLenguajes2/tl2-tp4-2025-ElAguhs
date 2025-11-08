using System.Collections.Generic;

namespace CadeteriaApp 
{
    public class CadeteDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty; 
        public string Direccion { get; set; } = string.Empty; 
        public string Telefono { get; set; } = string.Empty; 
        public List<PedidoDto> Pedidos { get; set; } = new List<PedidoDto>(); 
    }

    public class CadeteDtoIn
    {
        public string Nombre { get; set; } = string.Empty; 
        public string Direccion { get; set; } = string.Empty; 
        public string Telefono { get; set; } = string.Empty; 
    }
    
    public class CadeteDtoOut
    {
        public string Nombre { get; set; } = string.Empty; 
        public int Envios { get; set; }
    }
}