using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Inventario;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Cotizaciones;

    public class InventarioController : ControllerBase
    {
        readonly DapperContext _context;

        public InventarioController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Inventario/GetSearchItems")]
        [HttpGet]
        [HttpPost]
        public DataResult<InventariosResponse[]> GetSearchItems(InventariosRequest request)
        {
            InventariosResponse[] acciones = null;
            DataResult<InventariosResponse[]> response = null;

            try
            {
                acciones = _context.Inventario.GetSearchItems(request);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<InventariosResponse[]>(exception);
            }

            return response;
        }

    }
}
