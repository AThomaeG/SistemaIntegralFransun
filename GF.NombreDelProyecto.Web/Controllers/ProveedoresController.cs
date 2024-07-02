using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Proveedores;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;

    public class ProveedoresController : ControllerBase
    {
        readonly DapperContext _context;

        public ProveedoresController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Proveedores/GetSearchItems")]
        [HttpGet]
        [HttpPost]
        public DataResult<ProveedoresResponse[]> GetSearchItems(ProveedoresRequest request)
        {
            ProveedoresResponse[] acciones = null;
            DataResult<ProveedoresResponse[]> response = null;

            try
            {
                acciones = _context.Proveedores.GetSearchItems(request);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<ProveedoresResponse[]>(exception);
            }

            return response;
        }
    }
}
