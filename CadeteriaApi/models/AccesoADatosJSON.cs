using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CadeteriaApp
{
    public class AccesoADatosJSON : IAccesoADatos
    {

        private class RootDto
        {
            public CadeteriaDto cadeteria { get; set; }
            public List<CadeteDto> cadetes { get; set; }
            public List<PedidoDto> pedidos { get; set; }
        }
        private class CadeteriaDto
        {
            public string nombre { get; set; }
            public string telefono { get; set; }
        }
        private class CadeteDto
        {
            public int id { get; set; }
            public string nombre { get; set; }
            public string direccion { get; set; }
            public string telefono { get; set; }
        }
        private class ClienteDto
        {
            public string nombre { get; set; }
            public string direccion { get; set; }
            public string telefono { get; set; }
            public string datosReferenciaDireccion { get; set; }
        }
        private class PedidoDto
        {
            public int nro { get; set; }
            public string obs { get; set; }
            public string estado { get; set; }
            public int? cadeteId { get; set; }
            public ClienteDto cliente { get; set; }
        }

        private RootDto _cache;

        private RootDto LoadRoot(string rutaJson)
        {
            if (_cache != null) return _cache;

            string json = File.ReadAllText(rutaJson);
            var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _cache = JsonSerializer.Deserialize<RootDto>(json, opts) ?? new RootDto();


            _cache.cadetes ??= new List<CadeteDto>();
            _cache.pedidos ??= new List<PedidoDto>();
            _cache.cadeteria ??= new CadeteriaDto { nombre = "SIN_NOMBRE", telefono = "SIN_TEL" };

            return _cache;
        }


        public Cadeteria CargarCadeteria(string rutaJson)
        {
            var root = LoadRoot(rutaJson);


            var cad = new Cadeteria(root.cadeteria.nombre ?? "SIN_NOMBRE",
                                    root.cadeteria.telefono ?? "SIN_TEL");


            foreach (var c in root.cadetes)
            {
                cad.AgregarCadete(c.id, c.nombre ?? "", c.direccion ?? "", c.telefono ?? "");
            }


            foreach (var p in root.pedidos)
            {
                cad.AgregarPedido(
                    p.nro,
                    p.cliente?.nombre ?? "",
                    p.cliente?.direccion ?? "",
                    p.cliente?.telefono ?? "",
                    p.cliente?.datosReferenciaDireccion ?? "",
                    p.obs ?? ""
                );


                if (p.cadeteId.HasValue)
                {
                    cad.AsignarCadete(p.nro, p.cadeteId.Value); 
                }


                if (!string.IsNullOrWhiteSpace(p.estado)
                    && Enum.TryParse<EstadoPedido>(p.estado, out var est)
                    && est != EstadoPedido.Pendiente)
                {
                    var pedido = cad.ObtenerPedido(p.nro);
                    pedido?.CambiarEstado(est);
                }
            }

            return cad;
        }


        public List<Cadete> CargarCadetes(string rutaJson)
        {
            var root = LoadRoot(rutaJson);
            var lista = new List<Cadete>();
            foreach (var c in root.cadetes)
            {

                lista.Add(new Cadete(c.id, c.nombre ?? "", c.direccion ?? "", c.telefono ?? ""));
            }
            return lista;
        }

        public List<Pedido> CargarPedidos(string rutaJson)
        {
            var root = LoadRoot(rutaJson);
            var lista = new List<Pedido>();
            foreach (var p in root.pedidos)
            {

                var cli = new Cliente(p.cliente?.nombre ?? "",
                                      p.cliente?.direccion ?? "",
                                      p.cliente?.telefono ?? "",
                                      p.cliente?.datosReferenciaDireccion ?? "");
                var pedido = new Pedido(p.nro, cli, p.obs ?? "");
                if (!string.IsNullOrWhiteSpace(p.estado)
                    && Enum.TryParse<EstadoPedido>(p.estado, out var est)
                    && est != EstadoPedido.Pendiente)
                {
                    pedido.CambiarEstado(est);
                }
                lista.Add(pedido);
            }
            return lista;
        }
    }
}
