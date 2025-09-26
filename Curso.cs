using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica1_UML_ESCUELA
{
    internal class Curso
    {
        public string Nombre { get; set; }

        public Profesor Profesor { get; set; }

        private List<Alumno> Alumnos;

        public Curso()
        {
            this.Alumnos = new List<Alumno>();
        }

        public void AgregarAlumno(Alumno alumno)
        {
            this.Alumnos.Add(alumno);
        }

        public void MostrarAlumnos()
        {
            foreach (Alumno alumno in this.Alumnos)
            {
                alumno.MostrarDatos();
            }
        }

        public void MostrarInfoCurso()
        {
            Console.WriteLine("NOMBRE CURSO : " + this.Nombre);
        }


    }
}
