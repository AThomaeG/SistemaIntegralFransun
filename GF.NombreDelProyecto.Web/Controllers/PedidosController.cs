using Microsoft.AspNetCore.Mvc;

namespace GF.SistemaIntegralFransun.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using GF.NombreDelProyecto.Data.Models;
    using GF.NombreDelProyecto.Data.Models.Pedidos;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using GF.NombreDelProyecto.Data.Models.TipoServs;
    using GF.NombreDelProyecto.Data.Models.Permisos;
    using GF.NombreDelProyecto.Web.Pages.Pedidos;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using GF.NombreDelProyecto.Web.Pages.Roles;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Azure.Core;

    public class PedidosController : ControllerBase
    {
        readonly DapperContext _context;

        public PedidosController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Pedidos/GetPedidos")]
        [HttpGet]
        [HttpPost]
        public DataResult<PedidosResponse[]> GetPedidos(DateFilter filter)
        {
            PedidosResponse[] acciones = null;
            DataResult<PedidosResponse[]> response = null;

            try
            {
                acciones = _context.Pedidos.GetPedidos(filter);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<PedidosResponse[]>(exception);
            }

            return response;
        }

        
        [Route("api/Pedidos/Save")]
        [HttpGet]
        [HttpPost]
        public ResultadoResponse Save(PedidosRequest request)
        {
            var claims = User.Identity as System.Security.Claims.ClaimsIdentity;
            request.UserId = int.Parse(claims.FindFirst("Id").Value);
            return _context.Pedidos.Save(request);
        }

        [Route("api/Pedidos/GenerarPedidosAutomaticos")]
        [HttpGet]
        [HttpPost]
        public ResultadoResponse GenerarPedidosAutomaticos()
        {
            return _context.Pedidos.GenerarPedidosAutomaticos();
        }

        [Route("api/Pedidos/GetReportePedido")]
        [HttpGet]
        [HttpPost]
        public DataResult<PedidosReporte[]> GetReportePedido(PedidosGet filter)
        {
            PedidosReporte[] acciones = null;
            DataResult<PedidosReporte[]> response = null;

            try
            {
                acciones = _context.Pedidos.GetReportePedido(filter);
                response = DataResultHelper.Done(acciones);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.Fail<PedidosReporte[]>(exception);
            }

            return response;
        }


        public class Requestreportepedidos
        {
            public string fechaIni { get; set; }
            public string fechaFin { get; set; }
        }

        [Route("api/Pedidos/Getreportedepedidos")]
        [HttpPost]
        public string[] Getreportedepedidos()   //[FromBody] requestreportepedidos request)
        {
      

           // DateTime init = DateTime.Parse(request.fechaIni);
           // DateTime fin = DateTime.Parse(request.fechaFin);

            var response = _context.Pedidos.Reportedepedidos();
            Console.WriteLine(response);
            return response;
        }



    }
}
