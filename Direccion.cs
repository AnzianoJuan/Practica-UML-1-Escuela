using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica1_UML_ESCUELA
{
    internal class Direccion
    {
        public string Calle { get; set; }

        public int Numero { get; set; }


        public string ObtenerDireccion()
        {
            return $"CALLE : {this.Calle} - NUMERO : {this.Numero}";
        }
    }
}
