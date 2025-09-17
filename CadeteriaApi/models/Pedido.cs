using System;

namespace CadeteriaApp
{
    public class Pedido
    {
        private int nro;
        private string obs;
        private Cliente cliente;
        private EstadoPedido estado;

        private Cadete cadeteAsignado;

        public Pedido(int nro, Cliente cliente, string obs)
        {
            this.nro = nro;
            this.cliente = cliente;
            this.obs = obs;
            this.estado = EstadoPedido.Pendiente;
        }

        public int GetNro() => nro;
        public void SetNro(int nuevoNro) => nro = nuevoNro;

        public string GetObs() => obs;
        public void SetObs(string nuevaObs)
        {
            if (!string.IsNullOrEmpty(nuevaObs)) obs = nuevaObs;
        }

        public Cliente GetCliente() => cliente;

        
        public void SetClienteDatos(string nombre, string direccion, string telefono, string datosRef)
        {
            cliente = new Cliente(nombre, direccion, telefono, datosRef);
        }

        public EstadoPedido GetEstado() => estado;

        public string VerDireccionCliente() => cliente != null ? cliente.GetDireccion() : "";
        public string VerDatosCliente()
        {
            if (cliente == null) return "";
            return cliente.GetNombre() + " | " + cliente.GetDireccion() + " | " + cliente.GetTelefono() + " | " + cliente.GetDatosReferenciaDireccion();
        }

        public Cadete GetCadeteAsignado() => cadeteAsignado;

        
        internal void AsignarCadete(Cadete cad)
        {
            cadeteAsignado = cad;
            if (estado == EstadoPedido.Pendiente) estado = EstadoPedido.Asignado;
        }

        internal void QuitarCadete()
        {
            cadeteAsignado = null;
            if (estado == EstadoPedido.Asignado) estado = EstadoPedido.Pendiente;
        }

        public void CambiarEstado(EstadoPedido nuevoEstado)
        {
            bool valido = false;

            if (estado == EstadoPedido.Pendiente)
            {
                if (nuevoEstado == EstadoPedido.Asignado || nuevoEstado == EstadoPedido.Cancelado) valido = true;
            }
            else if (estado == EstadoPedido.Asignado)
            {
                if (nuevoEstado == EstadoPedido.Entregado || nuevoEstado == EstadoPedido.Cancelado) valido = true;
            }

            if (valido) estado = nuevoEstado;
        }
    }
}
