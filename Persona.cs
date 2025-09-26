using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica1_UML_ESCUELA
{
    internal abstract class Persona
    {
        public string Nombre { get; set; }

        public string Apellido { get; set; }

        public Direccion Direccion { get; set; }

        public string ObtenerNombreCompleto()
        {
            return $"NOMBRE : {this.Nombre} - {this.Apellido} DIRECCION : {this.Direccion.ObtenerDireccion()}";
        }

        public abstract void MostrarDatos();

    }
}
