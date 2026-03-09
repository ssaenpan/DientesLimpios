using DientesLimpios._Dominio.Entidades;
using DientesLimpios.Aplicacion.Contratos.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpiosPersistencia.Repositorios
{
    public class RepositorioConsultorios : Repositorio<Consultorio>, IRepositorioConsultorios
    {
        public RepositorioConsultorios(DientesLimpiosDbContext context): base(context)
        {
            
        }
    }
}
