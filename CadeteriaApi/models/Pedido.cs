using System;
using System.Collections.Generic;
using System.Linq;

namespace CadeteriaApp
{
    public class Pedido
    {
        // Propiedades públicas
        public int Nro { get; set; }
        public string Observacion { get; set; }
        public Cliente Cliente { get; set; }
        public EstadoPedido Estado { get; set; }
        public Cadete? CadeteAsignado { get; set; } // Puede ser nulo

        // --- ¡ESTE ES EL ARREGLO! ---
        // Constructor vacío para el Deserializador JSON
        public Pedido() {}

        // Constructor que usamos en la lógica
        public Pedido(int nro, Cliente cliente, string obs)
        {
            this.Nro = nro;
            this.Cliente = cliente;
            this.Observacion = obs;
            this.Estado = EstadoPedido.Pendiente;
            this.CadeteAsignado = null;
        }

        // Métodos
        public void AsignarCadete(Cadete cadete)
        {
            this.CadeteAsignado = cadete;
            this.Estado = EstadoPedido.Asignado;
        }

        public void CambiarEstado(EstadoPedido nuevoEstado)
        {
            this.Estado = nuevoEstado;
        }

        public decimal GetMonto()
        {
            return 500; // Asumo 500
        }
    }
}