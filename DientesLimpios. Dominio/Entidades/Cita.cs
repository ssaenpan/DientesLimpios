using DientesLimpios._Dominio.Enums;
using DientesLimpios._Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios._Dominio.Entidades
{
    public class Cita
    {
        public Guid Id { get; private set; }
        public Guid PacienteId { get; private set; }
        public Guid DentistaId { get; private set; }
        public Guid ConsultorioId { get; private set; }        
        public EstadoCita Estado { get; private set; }
        public IntervaloDeTiempo IntervaloDeTiempo { get; private set; }        

        // Relaciones
        public Paciente? Paciente { get; private set; }
        public Dentista? Dentista { get; private set; }
        public Consultorio? Consultorio { get; private set; }

        public Cita(Guid pacienteId, Guid destistaId, Guid consultorioId, IntervaloDeTiempo intervaloDeTiempo)
        {
            if (intervaloDeTiempo.Inicio < DateTime.UtcNow)
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("La fecha de inicio no puede ser en el pasado.");
            }

            PacienteId = pacienteId;
            DentistaId = destistaId;
            ConsultorioId = consultorioId;
            IntervaloDeTiempo = intervaloDeTiempo;
            Estado = EstadoCita.Programada;
            Id = Guid.NewGuid();
        }

        public void Cancelar()
        {
            if (Estado == EstadoCita.Cancelada)
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("La cita ya está cancelada.");
            }
            if (Estado == EstadoCita.Completada)
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("No se puede cancelar una cita completada.");
            }
            if (Estado != EstadoCita.Programada)
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("Solo se pueden cancelar citas programadas.");
            }
            Estado = EstadoCita.Cancelada;
        }

        public void Completar()
        {
            if (Estado == EstadoCita.Completada)
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("La cita ya está completada.");
            }
            if (Estado == EstadoCita.Cancelada)
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("No se puede completar una cita cancelada.");
            }
            if (Estado != EstadoCita.Programada)
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("Solo se pueden completar citas programadas.");
            }
            Estado = EstadoCita.Completada;
        }
    }
}
