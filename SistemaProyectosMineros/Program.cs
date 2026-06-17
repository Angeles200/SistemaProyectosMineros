using SistemaProyectosMineros;

GestorProyectos gestor = new GestorProyectos();

gestor.AgregarProyecto(
    new Proyecto("Reposicion Ferrobamba", 1753));

gestor.AgregarProyecto(
    new Proyecto("Coimolache Sulfuros", 598));

gestor.AgregarProyecto(
    new Proyecto("Mina Justa Subterranea", 500));

Console.WriteLine("===== PROYECTOS MINEROS =====");

foreach (var p in gestor.ObtenerProyectos())
{
    Console.WriteLine(
        p.Nombre + " - US$ " + p.Inversion + " millones");
}

Console.WriteLine();

Console.WriteLine(
    "Cantidad de proyectos: "
    + gestor.CantidadProyectos());

Console.WriteLine(
    "Inversion total: US$ "
    + gestor.TotalInversion() + " millones");