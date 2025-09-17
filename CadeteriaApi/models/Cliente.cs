using System;


namespace CadeteriaApp
{
    public class Cliente
    {

        private string nombre;
        private string direccion;
        private string telefono;
        private string datosReferenciaDireccion;



        public Cliente(string nombre, string direccion, string telefono, string datosReferenciaDireccion)
        {
            this.nombre = nombre;
            this.direccion = direccion;
            this.telefono = telefono;
            this.datosReferenciaDireccion = datosReferenciaDireccion;
        }



        public string GetNombre()
        {
            return nombre;
        }
        public void SetNombre(string nuevoNombre)
        {
            nombre = nuevoNombre;
        }


        public string GetDireccion()
        {
            return direccion;
        }
        public void SetDireccion(string nuevaDireccion)
        {
            direccion = nuevaDireccion;
        }


        public string GetTelefono()
        {
            return telefono;
        }
        public void SetTelefono(string nuevoTelefono)
        {
            telefono = nuevoTelefono;
        }


        public string GetDatosReferenciaDireccion()
        {
            return datosReferenciaDireccion;
        }
        public void SetDatosReferenciaDireccion(string nuevosDatos)
        {
            datosReferenciaDireccion = nuevosDatos;
        }
    }
}