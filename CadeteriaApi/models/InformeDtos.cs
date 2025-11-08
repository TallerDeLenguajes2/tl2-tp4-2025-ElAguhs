using System.Collections.Generic;

namespace CadeteriaApp 
{
    public class InformeDto
    {
        public int TotalEnvios { get; set; }
        public decimal MontoTotal { get; set; }
        public int TotalPedidos { get; set; }
        public List<CadeteDtoOut> EnviosPorCadete { get; set; } = new List<CadeteDtoOut>(); 
    }
}