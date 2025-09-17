using System;

namespace CadeteriaApp
{
    public class Cadete
    {
        private int id;
        private string nombre;
        private string direccion;
        private string telefono;

        public Cadete(int id, string nombre, string direccion, string telefono)
        {
            this.id = id;
            this.nombre = nombre;
            this.direccion = direccion;
            this.telefono = telefono;
        }

        public int GetId() => id;
        public void SetId(int nuevoId) => id = nuevoId;

        public string GetNombre() => nombre;
        public void SetNombre(string nuevoNombre) => nombre = nuevoNombre;

        public string GetDireccion() => direccion;
        public void SetDireccion(string nuevaDireccion) => direccion = nuevaDireccion;

        public string GetTelefono() => telefono;
        public void SetTelefono(string nuevoTelefono) => telefono = nuevoTelefono;
    }
}
