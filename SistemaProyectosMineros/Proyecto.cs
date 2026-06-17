namespace SistemaProyectosMineros
{
    public class Proyecto
    {
        public string Nombre { get; set; }
        public double Inversion { get; set; }

        public Proyecto(string nombre, double inversion)
        {
            Nombre = nombre;
            Inversion = inversion;
        }
    }
}