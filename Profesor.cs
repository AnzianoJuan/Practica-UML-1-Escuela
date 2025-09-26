using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica1_UML_ESCUELA
{
    internal class Profesor : Persona
    {
        public short LegajoDocente { get; set; }



        public override void MostrarDatos()
        {
            Console.WriteLine($"{this.ObtenerNombreCompleto()} - LEGAJO DOCENTE : {this.LegajoDocente}");
        }

        public void AsignarCurso(Curso curso)
        {
            curso.Profesor = this;
        }
    }
}
