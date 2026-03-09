using DientesLimpios._Dominio.Excepciones;
using DientesLimpios._Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Dominio.ObjetosDeValor
{
    [TestClass]
    public class IntervaloDeTiempoTests
    {
        [TestMethod]
        [ExpectedException(typeof(ExcepcionDeReglaDeNegocio))]
        public void Constructor_FechaInicioPosteriorAFechaFin_LanzaExcepcion()
        {
            new IntervaloDeTiempo(DateTime.UtcNow.AddHours(1), DateTime.UtcNow);
        }

    }
}
