using DientesLimpios._Dominio.Entidades;
using DientesLimpios._Dominio.Excepciones;
using DientesLimpios._Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Dominio.Entidades
{
    [TestClass]
    public class DentistaTests
    {
        [TestMethod]
        [ExpectedException(typeof(ExcepcionDeReglaDeNegocio))]
        public void Constructor_NombreNulo_LanzaExcepcion()
        {
            var email = new Email("ssaenpan@hotmail.com");
            new Dentista(null!, email);
        }
    }
}
