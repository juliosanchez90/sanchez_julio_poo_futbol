using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sanchez_saavedra_POO_Futbol
{
    public abstract class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public abstract string GetInfo();
    }
}
