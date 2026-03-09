using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios._Dominio.ObjetosDeValor
{
    public record Email
    {
        //Solo get porque es inmutable, no se puede cambiar el valor después de la creación
        public string Value { get; }
        public Email(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("El email del paciente no puede estar vacío.");
            }

            if (!email.Contains("@"))
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("El email del paciente no es válido.");
            }
            
            Value = email;
        }
    }
}
