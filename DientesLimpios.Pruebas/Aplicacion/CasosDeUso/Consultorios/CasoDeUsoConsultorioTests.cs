using DientesLimpios._Dominio.Entidades;
using DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Comandos.CrearConsultorio;
using DientesLimpios.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Aplicacion.Excepciones;
using FluentValidation;
using FluentValidation.Results;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Aplicacion.CasosDeUso.Consultorios
{
    [TestClass]
    public class CasoDeUsoConsultorioTests
    {
        private IRepositorioConsultorios repositorio;
        private IValidator<ComandoCrearConsultorio> validador;
        private IUnidadDeTrabajo unidadDeTrabajo;
        private CasoDeUsoCrearConsultorio casoDeUso;

        [TestInitialize]
        public void Setup()
        {
            repositorio = Substitute.For<IRepositorioConsultorios>();
            validador = Substitute.For<IValidator<ComandoCrearConsultorio>>();
            unidadDeTrabajo = Substitute.For<IUnidadDeTrabajo>();
            casoDeUso = new CasoDeUsoCrearConsultorio(repositorio, unidadDeTrabajo, validador);
        }

        [TestMethod]
        public async Task Handle_ComandoValido_ObtenemosIdConsultorio()
        {
            var comando = new ComandoCrearConsultorio { Nombre = "Consultorio A" };

            validador.ValidateAsync(comando).Returns(new FluentValidation.Results.ValidationResult());

            var consultorioCreado = new Consultorio("Consultorio A");
            repositorio.Agregar(Arg.Any<Consultorio>()).Returns(consultorioCreado);

            var resultado = await casoDeUso.Handle(comando);

            await validador.Received(1).ValidateAsync(comando);
            await repositorio.Received(1).Agregar(Arg.Any<Consultorio>());
            await unidadDeTrabajo.Received(1).Persistir();
            Assert.AreNotEqual(Guid.Empty, resultado);
        }

        [TestMethod]
        public async Task Handle_ComandoNoValido_LanzaExcepcion()
        {
            var comando = new ComandoCrearConsultorio { Nombre = "" };
            var resultadoInvalido = new ValidationResult(new[]
            {
                new ValidationFailure("Nombre", "El nombre es requerido")
            });

            validador.ValidateAsync(comando).Returns(resultadoInvalido);

            await Assert.ThrowsExceptionAsync<ExcepcionDeValidacion>(async () =>
                { await casoDeUso.Handle(comando);
            });

            await repositorio.DidNotReceive().Agregar(Arg.Any<Consultorio>());
        }

        [TestMethod]
        public async Task Handle_CuandoHayError_HacamosRollback()
        {
            var comando = new ComandoCrearConsultorio { Nombre = "Consultorio A" };
            repositorio.Agregar(Arg.Any<Consultorio>()).Throws<Exception>();
            validador.ValidateAsync(comando).Returns(new FluentValidation.Results.ValidationResult());

            await Assert.ThrowsExceptionAsync<Exception>(async () =>
            {
                var resultado = await casoDeUso.Handle(comando);
            });

            await unidadDeTrabajo.Received(1).Reversar();
        }
    }
}
