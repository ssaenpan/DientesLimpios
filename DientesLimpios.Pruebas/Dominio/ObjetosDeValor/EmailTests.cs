using DientesLimpios._Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Dominio.ObjetosDeValor
{
    [TestClass]
    public class EmailTests
    {
        [TestMethod]
        [ExpectedException(typeof(DientesLimpios._Dominio.Excepciones.ExcepcionDeReglaDeNegocio))]
        public void Constructor_EmailNulo_LanzaExcepcion()
        {
            new Email(null!);
            // Arrange
            //string email = null!;
            // Act
            //var emailObj = new Email(email);
            // Assert se maneja con el ExpectedException
        }

        [TestMethod]
        [ExpectedException(typeof(DientesLimpios._Dominio.Excepciones.ExcepcionDeReglaDeNegocio))]
        public void Constructor_EmailVacio_LanzaExcepcion()
        {
            new Email("ssaenpan.com");            
        }

        [TestMethod]
        public void Constructor_EmailValido_NoLanzaExcepcion()
        {
            // Arrange
            new Email("ssaenpan@hotmail.com");
        }

    }
}
