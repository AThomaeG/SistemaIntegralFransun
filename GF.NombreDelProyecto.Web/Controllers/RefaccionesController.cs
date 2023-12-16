using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Refacciones;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;

    public class RefaccionesController : ControllerBase
    {
        readonly DapperContext _context;

        public RefaccionesController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Refacciones/GetSearchItems")]
        [HttpGet]
        [HttpPost]
        public DataResult<RefaccionesResponse[]> GetSearchItems(RefaccionesRequest request)
        {
            RefaccionesResponse[] acciones = null;
            DataResult<RefaccionesResponse[]> response = null;

            try
            {
                acciones = _context.Refacciones.GetSearchItems(request);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<RefaccionesResponse[]>(exception);
            }

            return response;
        }
    }
}
