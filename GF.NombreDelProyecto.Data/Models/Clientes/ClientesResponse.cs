using GF.NombreDelProyecto.Data.Models.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.Clientes
{
    public class ClientesResponse
    {
        public string? id_asesor { get; set; }
        public string? idCliente { get; set; }
        public string? nombre { get; set; }
    }
}
