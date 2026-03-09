using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios._Dominio.Entidades
{
    public class Consultorio
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; } = null!;

        public Consultorio(string nombre)
        {
            if(string.IsNullOrWhiteSpace(nombre))
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("El nombre del consultorio no puede estar vacío.");
            }

            Nombre = nombre;
            Id = Guid.NewGuid();
            //CreateVersion7 solo en version 9 en adelante.
        }
    }
}
