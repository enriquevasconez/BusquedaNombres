using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusquedaDatosColeccion
{
    public class Escuela
    {
        private List<Estudiante> estudiantes;
        public Escuela()
        {
            estudiantes = new List<Estudiante>();
        }

        public void agregarEstudiante(Estudiante nuevoEstudiante)
        {
            estudiantes.Add(nuevoEstudiante);
        }

        public bool buscarPorNombre(String nombre)
        {
            bool encontrado = false;
            int i = 0;
            while (encontrado ==false && i <estudiantes.Count)
            {
                if (estudiantes[i].nombre.Equals(nombre))
                {
                    encontrado = true;
                } else
                {
                    i++;
                }
            }
            if (encontrado)
            {
                Console.WriteLine("Nombre: " + estudiantes[i].nombre + "\n" + "Edad: " + estudiantes[i].edad + "\n"
                    + "Calificación: " + estudiantes[i].calificacion);
                return false;

            }
            else
            {
                Console.WriteLine("No exite el nombre, intente nuevamente");
                return true;
            }
        }
    }
}
