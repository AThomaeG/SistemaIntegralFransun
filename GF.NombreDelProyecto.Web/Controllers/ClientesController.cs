using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Clientes;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;

    public class ClientesController : ControllerBase
    {
        readonly DapperContext _context;

        public ClientesController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Clientes/GetSearchItems")]
        [HttpGet]
        [HttpPost]
        public DataResult<ClientesResponse[]> GetSearchItems(ClientesRequest request)
        {
            ClientesResponse[] acciones = null;
            DataResult<ClientesResponse[]> response = null;

            try
            {
                acciones = _context.Clientes.GetSearchItems(request);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<ClientesResponse[]>(exception);
            }

            return response;
        }
    }
}
