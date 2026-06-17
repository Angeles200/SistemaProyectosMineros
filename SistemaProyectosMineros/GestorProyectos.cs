using System.Collections.Generic;
using System.Linq;

namespace SistemaProyectosMineros
{
    public class GestorProyectos
    {
        private List<Proyecto> proyectos = new List<Proyecto>();

        public void AgregarProyecto(Proyecto proyecto)
        {
            proyectos.Add(proyecto);
        }

        public int CantidadProyectos()
        {
            return proyectos.Count;
        }

        public double TotalInversion()
        {
            return proyectos.Sum(p => p.Inversion);
        }

        public Proyecto BuscarProyecto(string nombre)
        {
            return proyectos.FirstOrDefault(p => p.Nombre == nombre);
        }

        public List<Proyecto> ObtenerProyectos()
        {
            return proyectos;
        }
    }
}