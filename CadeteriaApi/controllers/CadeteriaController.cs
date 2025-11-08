using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace CadeteriaApp 
{
    [ApiController]
    [Route("[controller]")]
    public class CadeteriaController : ControllerBase
    {
        private readonly ILogger<CadeteriaController> _logger;
        private Cadeteria cadeteria; 
        private AccesoADatosCadeteria ADCadeteria;
        private AccesoADatosCadetes ADCadetes;
        private AccesoADatosPedidos ADPedidos;

        public CadeteriaController(ILogger<CadeteriaController> logger)
        {
            _logger = logger;
            ADCadeteria = new AccesoADatosCadeteria();
            ADCadetes = new AccesoADatosCadetes();
            ADPedidos = new AccesoADatosPedidos();

            cadeteria = ADCadeteria.Obtener();
            cadeteria.ListaCadetes = ADCadetes.Obtener();
            cadeteria.ListaPedidos = ADPedidos.Obtener();
        }

        [HttpGet("cadetes")]
        public ActionResult<IEnumerable<Cadete>> GetCadetes()
        {
            return Ok(cadeteria.GetCadetes());
        }

        [HttpGet("pedidos")]
        public ActionResult<IEnumerable<Pedido>> GetPedidos()
        {
            return Ok(cadeteria.GetPedidos());
        }

        [HttpGet("informe")]
        public ActionResult<InformeDto> GetInforme()
        {
            return Ok(cadeteria.GetInforme());
        }

        [HttpPost("pedidos")]
        public ActionResult<PedidoDto> PostPedido(PedidoDtoIn pedidoDto)
        {
            var nuevoPedido = cadeteria.CrearPedido(pedidoDto);
            ADPedidos.Guardar(cadeteria.GetPedidos());
            return Ok(nuevoPedido);
        }

        [HttpPut("pedidos/asignar")]
        public ActionResult<Pedido> PutAsignarPedido(int idPedido, int idCadete)
        {
            var pedido = cadeteria.AsignarPedido(idPedido, idCadete);
            if (pedido == null) return NotFound("Pedido o cadete no encontrado");
            
            ADPedidos.Guardar(cadeteria.GetPedidos());
            return Ok(pedido);
        }

        [HttpPut("pedidos/estado")]
        public ActionResult<Pedido> PutCambiarEstado(int idPedido, int estado)
        {
            var pedido = cadeteria.CambiarEstado(idPedido, estado);
            if (pedido == null) return NotFound("Pedido no encontrado");
            
            ADPedidos.Guardar(cadeteria.GetPedidos());
            return Ok(pedido);
        }

        [HttpPut("pedidos/reasignar")]
        public ActionResult<Pedido> PutCambiarCadete(int idPedido, int idCadete)
        {
            var pedido = cadeteria.ReasignarPedido(idPedido, idCadete); 
            if (pedido == null) return NotFound("Pedido o cadete no encontrado");
            
            ADPedidos.Guardar(cadeteria.GetPedidos());
            return Ok(pedido);
        }
    }
}