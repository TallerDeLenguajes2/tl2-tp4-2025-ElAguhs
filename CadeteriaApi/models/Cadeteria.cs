using System;
using System.Collections.Generic;

namespace CadeteriaApp
{
    public class Cadeteria
    {
        private string nombre;
        private string telefono;
        private List<Cadete> listadoCadetes;
        private List<Pedido> listadoPedidos; 

        public Cadeteria(string nombre, string telefono)
        {
            this.nombre = nombre;
            this.telefono = telefono;
            this.listadoCadetes = new List<Cadete>();
            this.listadoPedidos = new List<Pedido>();
        }

        public string GetNombre() => nombre;
        public void SetNombre(string nuevoNombre) => nombre = nuevoNombre;

        public string GetTelefono() => telefono;
        public void SetTelefono(string nuevoTelefono) => telefono = nuevoTelefono;

        public List<Cadete> GetCadetes() => listadoCadetes;
        public List<Pedido> GetPedidos() => listadoPedidos;

        
        public void AgregarCadete(int id, string nombre, string direccion, string telefono)
        {
            listadoCadetes.Add(new Cadete(id, nombre, direccion, telefono));
        }

        public void AgregarPedido(
            int nro,
            string clienteNombre,
            string clienteDireccion,
            string clienteTelefono,
            string clienteDatosRef,
            string obs)
        {
            var cli = new Cliente(clienteNombre, clienteDireccion, clienteTelefono, clienteDatosRef);
            var p = new Pedido(nro, cli, obs);
            listadoPedidos.Add(p);
        }

        
        public List<Pedido> GetPedidosNoAsignados()
        {
            var r = new List<Pedido>();
            for (int i = 0; i < listadoPedidos.Count; i++)
                if (listadoPedidos[i].GetCadeteAsignado() == null) r.Add(listadoPedidos[i]);
            return r;
        }

        public List<Pedido> GetPedidosDeCadete(int idCadete)
        {
            var r = new List<Pedido>();
            for (int i = 0; i < listadoPedidos.Count; i++)
            {
                var c = listadoPedidos[i].GetCadeteAsignado();
                if (c != null && c.GetId() == idCadete) r.Add(listadoPedidos[i]);
            }
            return r;
        }

        private Cadete BuscarCadetePorId(int idCadete)
        {
            for (int i = 0; i < listadoCadetes.Count; i++)
                if (listadoCadetes[i].GetId() == idCadete) return listadoCadetes[i];
            return null;
        }

        public Pedido ObtenerPedido(int nroPedido)
        {
            for (int i = 0; i < listadoPedidos.Count; i++)
                if (listadoPedidos[i].GetNro() == nroPedido) return listadoPedidos[i];
            return null;
        }

        private bool DisponibilidadCadete(int idCadete)
        {
            int activos = 0;
            for (int i = 0; i < listadoPedidos.Count; i++)
            {
                var p = listadoPedidos[i];
                var c = p.GetCadeteAsignado();
                if (c != null && c.GetId() == idCadete)
                {
                    var e = p.GetEstado();
                    if (e == EstadoPedido.Pendiente || e == EstadoPedido.Asignado) activos++;
                }
            }
            return activos < 3;
        }

        
        public bool AsignarCadete(int idPedido, int idCadete) 
        {
            var p = ObtenerPedido(idPedido);
            if (p == null) return false;

            var destino = BuscarCadetePorId(idCadete);
            if (destino == null) return false;

            if (!DisponibilidadCadete(idCadete)) return false;

            var actual = p.GetCadeteAsignado();
            if (actual != null && actual.GetId() == idCadete) return true; 

            if (actual != null) p.QuitarCadete(); 
            p.AsignarCadete(destino);             
            return true;
        }

        public bool ReasignarPedido(int idPedido, int idNuevoCadete)
        {
            return AsignarCadete(idPedido, idNuevoCadete);
        }

        
        public int CantidadTotalPedidos() => listadoPedidos.Count;

        public int CantidadDisponiblesCadetes()
        {
            int cont = 0;
            for (int i = 0; i < listadoCadetes.Count; i++)
                if (DisponibilidadCadete(listadoCadetes[i].GetId())) cont++;
            return cont;
        }

        public EstadoPedido GetEstadoPedido(int idPedido)
        {
            var p = ObtenerPedido(idPedido);
            return p != null ? p.GetEstado() : EstadoPedido.Pendiente;
        }

        public bool MarcarEntregado(int idPedido)
        {
            var p = ObtenerPedido(idPedido);
            if (p == null) return false;
            p.CambiarEstado(EstadoPedido.Entregado);
            return true;
        }

        public bool MarcarEstado(int idPedido, EstadoPedido nuevoEstado)
        {
            var p = ObtenerPedido(idPedido);
            if (p == null) return false;
            p.CambiarEstado(nuevoEstado);
            return true;
        }

        public int JornalACobrar(int idCadete)
        {
            const int TarifaPorEntrega = 500;
            int entregados = 0;
            for (int i = 0; i < listadoPedidos.Count; i++)
            {
                var p = listadoPedidos[i];
                var c = p.GetCadeteAsignado();
                if (c != null && c.GetId() == idCadete && p.GetEstado() == EstadoPedido.Entregado)
                    entregados++;
            }
            return entregados * TarifaPorEntrega;
        }
    }
}
