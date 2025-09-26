using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica1_UML_ESCUELA
{
    internal class Alumno : Persona
    {
        public int Legajo { get; set; }


        public override void MostrarDatos()
        {
            Console.WriteLine(this.ObtenerNombreCompleto() + "LEGAJO : " + this.Legajo);
        }

        public void Inscribirse(Curso curso)
        {
            curso.AgregarAlumno(this);  
        }
    }
}
