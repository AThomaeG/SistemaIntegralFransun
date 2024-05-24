using GF.NombreDelProyecto.Data.Models.ReposicionAB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.ReposicionAB
{
    public class ReposicionABResponse
    {
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? AbcCodeAnt { get; set; }
        public string? AbcCode { get; set; }
        public string? IdSucursal { get; set; }
        public string? NombreSuc {  get; set; }
        public string? nombresuc { get; set; }
        public decimal Mes12 { get; set; }
        public decimal Mes11 { get; set; }
        public decimal Mes10 { get; set; }
        public decimal Mes9 { get; set; }
        public decimal Mes8 { get; set; }
        public decimal Mes7 { get; set; }
        public decimal Mes6 { get; set; }
        public decimal Mes5 { get; set; }
        public decimal Mes4 { get; set; }
        public decimal Mes3 { get; set; }
        public decimal Mes2 { get; set; }
        public decimal Mes1 { get; set; }
        public decimal Prom { get; set; }
        public decimal Disponible { get; set; }
        public decimal PorPedir { get; set; }
        public decimal Especial { get; set; }
        public DateTime fechaultcompra { get; set; }
        public DateTime Fecha { get; set; }
        public decimal ultimoprecio { get; set; }
        public string? ultprov { get; set; }
        public string? nombreprov { get; set; }

    }
}
