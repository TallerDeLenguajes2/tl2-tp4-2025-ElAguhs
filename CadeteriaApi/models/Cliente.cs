using System;
using System.Collections.Generic;
using System.Linq;

namespace CadeteriaApp
{
    public class Cliente
    {
        // Propiedades públicas
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string DatosReferenciaDireccion { get; set; }

        // --- ¡ESTE ES EL ARREGLO! ---
        // Constructor vacío para el Deserializador JSON
        public Cliente() {}

        // Constructor que usamos en la lógica
        public Cliente(string nombre, string direccion, string telefono, string datosReferenciaDireccion)
        {
            this.Nombre = nombre;
            this.Direccion = direccion;
            this.Telefono = telefono;
            this.DatosReferenciaDireccion = datosReferenciaDireccion;
        }
    }
}