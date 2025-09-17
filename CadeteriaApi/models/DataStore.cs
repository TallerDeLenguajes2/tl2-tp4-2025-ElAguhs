using System.Collections.Generic;
using CadeteriaApp; 

namespace CadeteriaApi.Models
{
    public static class DataStore
    {
        
        public static Cadeteria Cad { get; } = new Cadeteria("Mi Cadetería", "381-0000000");
    }
}
