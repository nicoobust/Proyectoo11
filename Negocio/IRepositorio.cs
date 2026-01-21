using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public interface IRepositorio<T>
    {
        List<T> ObtenerTodos();
        public void GuardarTodos(List<T> entidades);
    }
}
