using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios._Dominio.ObjetosDeValor
{
    public record IntervaloDeTiempo
    {
        public DateTime Inicio { get; }
        public DateTime Fin { get; }
        public IntervaloDeTiempo(DateTime inicio, DateTime fin)
        {
            if (fin <= inicio)
            {
                throw new Excepciones.ExcepcionDeReglaDeNegocio("La fecha de fin debe ser posterior a la fecha de inicio.");
            }           

            Inicio = inicio;
            Fin = fin;
        }
    }
}
