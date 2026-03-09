using DientesLimpios._Dominio.Entidades;
using DientesLimpios._Dominio.Enums;
using DientesLimpios._Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Dominio.Entidades
{
    [TestClass]
    public class CitaTets
    {
        private Guid _dentistaId = Guid.NewGuid();
        private Guid _pacienteId = Guid.NewGuid();
        private Guid _consultorioId = Guid.NewGuid();
        private IntervaloDeTiempo _intervalo = new IntervaloDeTiempo(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2));

        [TestMethod]
        public void Constructor_CitaValida_EstadoEsProgramada()
        {
            var cita = new Cita(_dentistaId, _pacienteId, _consultorioId, _intervalo);
            Assert.AreNotEqual(Guid.Empty, cita.Id);
            //Assert.AreEqual(_dentistaId, cita.DentistaId);
            //Assert.AreEqual(_pacienteId, cita.PacienteId);
            //Assert.AreEqual(_consultorioId, cita.ConsultorioId);
            Assert.AreEqual(_intervalo, cita.IntervaloDeTiempo);
            Assert.AreEqual(EstadoCita.Programada, cita.Estado);
        }
    }
}
