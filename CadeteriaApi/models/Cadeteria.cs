using System;
using System.Collections.Generic;
using System.Linq;

namespace CadeteriaApp
{
    public class Cadeteria
    {
        public string Nombre { get; set; } = string.Empty; 
        public string Telefono { get; set; } = string.Empty; 
        public List<Cadete> ListaCadetes { get; set; } = new List<Cadete>(); 
        public List<Pedido> ListaPedidos { get; set; } = new List<Pedido>(); 

        public Cadeteria(string nombre, string telefono)
        {
            this.Nombre = nombre;
            this.Telefono = telefono;
        }

        public PedidoDto CrearPedido(PedidoDtoIn pedidoDto)
        {
            var cliente = new Cliente(pedidoDto.ClienteNombre, pedidoDto.ClienteDireccion, pedidoDto.ClienteTelefono, pedidoDto.DatosReferenciaDireccion);
            var nuevoPedido = new Pedido(ListaPedidos.Count + 1, cliente, pedidoDto.Observacion); 
            
            ListaPedidos.Add(nuevoPedido);
            
            return new PedidoDto
            {
                Nro = nuevoPedido.Nro, 
                Observacion = nuevoPedido.Observacion,
                ClienteNombre = nuevoPedido.Cliente.Nombre,
                Estado = nuevoPedido.Estado.ToString()
            };
        }

        public Pedido? AsignarPedido(int idPedido, int idCadete) 
        {
            var pedido = ListaPedidos.FirstOrDefault(p => p.Nro == idPedido);
            var cadete = ListaCadetes.FirstOrDefault(c => c.Id == idCadete);

            if (pedido != null && cadete != null)
            {
                pedido.AsignarCadete(cadete);
                return pedido;
            }
            return null; 
        }

        public Pedido? CambiarEstado(int idPedido, int estado) 
        {
            var pedido = ListaPedidos.FirstOrDefault(p => p.Nro == idPedido);
            if (pedido != null)
            {
                pedido.CambiarEstado((EstadoPedido)estado);
                return pedido;
            }
            return null; 
        }

        public Pedido? ReasignarPedido(int idPedido, int idCadete) 
        {
            return AsignarPedido(idPedido, idCadete);
        }

        public List<Pedido> GetPedidos() => ListaPedidos;
        public List<Cadete> GetCadetes() => ListaCadetes;

        public InformeDto GetInforme()
        {
            return new InformeDto
            {
                TotalEnvios = ListaPedidos.Count(p => p.Estado == EstadoPedido.Entregado),
                TotalPedidos = ListaPedidos.Count,
                
                MontoTotal = ListaPedidos.Where(p => p.Estado == EstadoPedido.Entregado).Sum(p => p.GetMonto()), 
                EnviosPorCadete = ListaCadetes.Select(c => new CadeteDtoOut
                {
                    Nombre = c.Nombre,
                    Envios = c.GetCantPedidosEntregados()
                }).ToList()
            };
        }
    }
}