using System.Linq;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using CadeteriaApp;
using CadeteriaApi.Models;

namespace CadeteriaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CadeteriaController : ControllerBase
    {
        // GET /api/cadeteria/cadetes
        [HttpGet("cadetes")]
        public ActionResult<List<CadeteDto>> GetCadetes()
        {
            var lista = DataStore.Cad.GetCadetes()
                .Select(c => new CadeteDto {
                    Id = c.GetId(),
                    Nombre = c.GetNombre(),
                    Direccion = c.GetDireccion(),
                    Telefono = c.GetTelefono()
                })
                .ToList();
            return Ok(lista);
        }

        // GET /api/cadeteria/pedidos  (ya lo tenías)
        [HttpGet("pedidos")]
        public ActionResult<List<PedidoDto>> GetPedidos()
        {
            var lista = DataStore.Cad.GetPedidos()
                .Select(p => new PedidoDto {
                    Nro = p.GetNro(),
                    Obs = p.GetObs(),
                    Estado = (int)p.GetEstado(),
                    CadeteId = p.GetCadeteAsignado()?.GetId(),
                    ClienteNombre = p.GetCliente()?.GetNombre() ?? "",
                    ClienteDireccion = p.GetCliente()?.GetDireccion() ?? "",
                    ClienteTelefono = p.GetCliente()?.GetTelefono() ?? "",
                    ClienteDatosRef = p.GetCliente()?.GetDatosReferenciaDireccion() ?? ""
                })
                .ToList();
            return Ok(lista);
        }

        // GET /api/cadeteria/informe
        [HttpGet("informe")]
        public ActionResult<InformeDto> GetInforme()
        {
            var pedidos = DataStore.Cad.GetPedidos();
            int total = pedidos.Count, pend = 0, asig = 0, entr = 0, canc = 0;
            foreach (var p in pedidos)
            {
                var e = p.GetEstado();
                if (e == EstadoPedido.Pendiente) pend++;
                else if (e == EstadoPedido.Asignado) asig++;
                else if (e == EstadoPedido.Entregado) entr++;
                else if (e == EstadoPedido.Cancelado) canc++;
            }

            var cadetes = DataStore.Cad.GetCadetes();
            int totalGanado = 0, maxEntregas = -1; string nombreTop = "";
            var porCadete = new List<InformeCadeteDto>();

            foreach (var c in cadetes)
            {
                int cPend = 0, cAsig = 0, cEnt = 0, cCan = 0;
                foreach (var p in pedidos)
                {
                    var ac = p.GetCadeteAsignado();
                    if (ac != null && ac.GetId() == c.GetId())
                    {
                        var e = p.GetEstado();
                        if (e == EstadoPedido.Pendiente) cPend++;
                        else if (e == EstadoPedido.Asignado) cAsig++;
                        else if (e == EstadoPedido.Entregado) cEnt++;
                        else if (e == EstadoPedido.Cancelado) cCan++;
                    }
                }
                int jornal = DataStore.Cad.JornalACobrar(c.GetId());
                totalGanado += jornal;

                porCadete.Add(new InformeCadeteDto {
                    Id = c.GetId(), Nombre = c.GetNombre(),
                    Pend = cPend, Asig = cAsig, Ent = cEnt, Canc = cCan, Jornal = jornal
                });
                if (cEnt > maxEntregas) { maxEntregas = cEnt; nombreTop = c.GetNombre(); }
            }

            double tasa = total > 0 ? (double)entr * 100.0 / total : 0.0;
            return Ok(new InformeDto {
                Total = total, Pendientes = pend, Asignados = asig, Entregados = entr, Cancelados = canc,
                TasaEntrega = tasa, CadeteTop = nombreTop, MaxEntregas = maxEntregas, TotalAPagar = totalGanado,
                PorCadete = porCadete
            });
        }

        // POST /api/cadeteria/pedido
        [HttpPost("pedido")]
        public IActionResult AgregarPedido([FromBody] PedidoAltaDto dto)
        {
            if (dto == null || dto.Nro <= 0) return BadRequest("Datos inválidos.");
            if (DataStore.Cad.ObtenerPedido(dto.Nro) != null)
                return Conflict($"El pedido {dto.Nro} ya existe.");

            DataStore.Cad.AgregarPedido(dto.Nro, dto.ClienteNombre, dto.ClienteDireccion,
                                        dto.ClienteTelefono, dto.ClienteDatosRef, dto.Obs);
            return CreatedAtAction(nameof(GetPedidos), null, new { id = dto.Nro });
        }

        // PUT /api/cadeteria/asignar?idPedido=101&idCadete=1
        [HttpPut("asignar")]
        public IActionResult AsignarPedido([FromQuery] int idPedido, [FromQuery] int idCadete)
        {
            if (DataStore.Cad.ObtenerPedido(idPedido) == null)
                return NotFound($"Pedido {idPedido} no encontrado.");

            if (!DataStore.Cad.AsignarCadete(idPedido, idCadete))
                return BadRequest("No se pudo asignar (verifique idCadete o disponibilidad).");

            return Ok();
        }

        // PUT /api/cadeteria/estado?idPedido=101&nuevoEstado=2
        [HttpPut("estado")]
        public IActionResult CambiarEstadoPedido([FromQuery] int idPedido, [FromQuery] int nuevoEstado)
        {
            if (DataStore.Cad.ObtenerPedido(idPedido) == null)
                return NotFound($"Pedido {idPedido} no encontrado.");

            if (!System.Enum.IsDefined(typeof(EstadoPedido), nuevoEstado))
                return BadRequest("Estado inválido.");

            if (!DataStore.Cad.MarcarEstado(idPedido, (EstadoPedido)nuevoEstado))
                return BadRequest("Transición no válida.");

            return Ok();
        }

        // PUT /api/cadeteria/cambiar-cadete?idPedido=101&idNuevoCadete=2
        [HttpPut("cambiar-cadete")]
        public IActionResult CambiarCadetePedido([FromQuery] int idPedido, [FromQuery] int idNuevoCadete)
        {
            if (DataStore.Cad.ObtenerPedido(idPedido) == null)
                return NotFound($"Pedido {idPedido} no encontrado.");

            if (!DataStore.Cad.ReasignarPedido(idPedido, idNuevoCadete))
                return BadRequest("No se pudo reasignar (verifique ids o disponibilidad).");

            return Ok();
        }
    }
}
