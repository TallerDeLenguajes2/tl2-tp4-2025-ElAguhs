using System;
using System.Collections.Generic;
using System.Linq;

namespace CadeteriaApp
{
    public class Cadete
    {
        // Propiedades públicas
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public List<Pedido> Pedidos { get; set; }

        // --- ¡ESTE ES EL ARREGLO! ---
        // Constructor vacío para el Deserializador JSON
        public Cadete() {}

        // Constructor que usamos en la lógica
        public Cadete(int id, string nombre, string direccion, string telefono)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Direccion = direccion;
            this.Telefono = telefono;
            this.Pedidos = new List<Pedido>();
        }

        // Métodos
        public void AsignarPedido(Pedido pedido)
        {
            if (this.Pedidos != null)
            {
                this.Pedidos.Add(pedido);
            }
        }

        public int GetCantPedidosEntregados()
        {
            if (this.Pedidos != null)
            {
                return this.Pedidos.Count(p => p.Estado == EstadoPedido.Entregado); 
            }
            return 0;
        }

        public decimal GetTotalPedidosEntregados()
        {
            if (this.Pedidos != null)
            {
                return this.Pedidos.Sum(p => p.GetMonto()); 
            }
            return 0;
        }
    }
}