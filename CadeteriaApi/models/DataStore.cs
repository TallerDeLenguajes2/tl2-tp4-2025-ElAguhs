using CadeteriaApp;

namespace CadeteriaApi.Models
{
    public static class DataStore
    {
        public static Cadeteria Cad { get; } = new Cadeteria("Mi Cadetería", "381-0000000");

        static DataStore()
        {
            Cad.AgregarCadete(1, "Ana", "25 de Mayo 100", "381-1111111");
            Cad.AgregarCadete(2, "Luis", "San Martín 200", "381-2222222");
        }
    }
}
