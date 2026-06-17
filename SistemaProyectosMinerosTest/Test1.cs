using Microsoft.VisualStudio.TestTools.UnitTesting;
using SistemaProyectosMineros;

namespace SistemaProyectosMinerosTest
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void DebeContarProyectos()
        {
            GestorProyectos gestor = new GestorProyectos();

            gestor.AgregarProyecto(
                new Proyecto("Ferrobamba", 1753));

            Assert.AreEqual(
                1,
                gestor.CantidadProyectos());
        }

        [TestMethod]
        public void DebeCalcularInversion()
        {
            GestorProyectos gestor = new GestorProyectos();

            gestor.AgregarProyecto(
                new Proyecto("Ferrobamba", 1753));

            gestor.AgregarProyecto(
                new Proyecto("Coimolache", 598));

            Assert.AreEqual(
                2351,
                gestor.TotalInversion());
        }

        [TestMethod]
        public void DebeBuscarProyecto()
        {
            GestorProyectos gestor = new GestorProyectos();

            gestor.AgregarProyecto(
                new Proyecto("Ferrobamba", 1753));

            Proyecto p =
                gestor.BuscarProyecto("Ferrobamba");

            Assert.IsNotNull(p);
        }
    }
}