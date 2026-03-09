using DientesLimpios._Dominio.Entidades;
using DientesLimpios.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Aplicacion.Excepciones;
using DientesLimpios.Aplicacion.Utilidades.Mediador;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Comandos.CrearConsultorio
{
    public class CasoDeUsoCrearConsultorio : IRequestHandler<ComandoCrearConsultorio, Guid>
    {
        private readonly IRepositorioConsultorios repositorio;
        private readonly IUnidadDeTrabajo unidadDeTrabajo;
        private readonly IValidator<ComandoCrearConsultorio> validador;

        public CasoDeUsoCrearConsultorio(IRepositorioConsultorios repositorio, IUnidadDeTrabajo unidadDeTrabajo, IValidator<ComandoCrearConsultorio> validador)
        {
            this.repositorio = repositorio;
            this.unidadDeTrabajo = unidadDeTrabajo;
            this.validador = validador;
        }
        public async Task<Guid> Handle(ComandoCrearConsultorio comando)
        {
            var resultadoValidacion = await validador.ValidateAsync(comando);

            if(!resultadoValidacion.IsValid)
            {
                // Aquí podrías lanzar una excepción personalizada o retornar un resultado de error
                throw new ExcepcionDeValidacion(resultadoValidacion);
            }

            var consultorio = new Consultorio(comando.Nombre);
            try
            {
                var respuesta = await repositorio.Agregar(consultorio);
                await unidadDeTrabajo.Persistir();
                return respuesta.Id;
            }
            catch (Exception)
            {
                await unidadDeTrabajo.Reversar();
                throw; // Re-lanzamos la excepción para que sea manejada por el controlador o middleware
            }           

            // Aquí iría la lógica para crear un consultorio, como validar el comando,
            // interactuar con el repositorio para guardar el nuevo consultorio, etc.
            // Por ahora, simplemente retornaremos un nuevo Guid para simular la creación.
            //await Task.Delay(100); // Simulamos una operación asincrónica
            //return Guid.NewGuid(); // Retorna un nuevo Guid como ID del consultorio creado
        }
    }
}
