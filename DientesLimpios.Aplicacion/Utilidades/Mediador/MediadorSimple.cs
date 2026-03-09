using DientesLimpios.Aplicacion.Excepciones;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.Utilidades.Mediador
{
    public class MediadorSimple : IMediator
    {
        private readonly IServiceProvider serviceProvider;

        public MediadorSimple(IServiceProvider serviceProvider)
        { 
            this.serviceProvider = serviceProvider;
        }
        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
        {
            var tipoValidador  = typeof(IValidator<>).MakeGenericType(request.GetType());

            var validador = serviceProvider.GetService(tipoValidador);

            if (validador is not null)
            {
                var metodoValidar = tipoValidador.GetMethod("ValidateAsync");
                var tareaValidar = await (Task<ValidationResult>)metodoValidar!.Invoke(validador, [request, CancellationToken.None])!;                

                if (!tareaValidar.IsValid)
                {                    
                    throw new ExcepcionDeValidacion(tareaValidar));
                }
            }


            var tipoCasoDeUso = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));

            var casoDeUso = serviceProvider.GetService(tipoCasoDeUso);

            if ( casoDeUso is null)
            {
                throw new ExcepcionDeMediador($"No se encontro un handler para {request.GetType().Name}");
            }

            var metodo = tipoCasoDeUso.GetMethod("Handle");
            return await (Task<TResponse>)metodo.Invoke(casoDeUso, new object[] { request });
        }
    }
}
