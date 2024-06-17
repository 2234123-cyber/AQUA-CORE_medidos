using System.Collections.Generic;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using AQUA_CORE.Models.Padron;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioVUsuarios
    {
        Task<IEnumerable<VUsuario>> ObtenerListadoAsync();
        Task<VUsuario> ObtenerPorCuentaAsync(string cuenta);
    }
}
