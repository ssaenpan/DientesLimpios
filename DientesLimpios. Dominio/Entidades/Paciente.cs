using DientesLimpios._Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios._Dominio.Entidades
{
    public class Paciente
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; } = null!;
        public Email Email { get; private set; } = null!;

        public Paciente(string nombre, Email email)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("El nombre del paciente no puede estar vacío.");
            }

            if (email is null)
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("El email del dentista no puede ser nulo.");
            }

            Id = Guid.NewGuid();
            Nombre = nombre;
            Email = email;
        }
    }
}
