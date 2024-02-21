using GF.NombreDelProyecto.Data.Models.RefaccionesServ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GF.NombreDelProyecto.Data.Models.RefaccionesServ
{
    public class RefaccionesServPDF
    {
        public string? empresa_nombre { get; set; }
        public string? empresa_direccion { get; set; }
        public string? empresa_rfc { get; set; }
        public string? empresa_correo { get; set; }
        public string? usuario_nombre { get; set; }
        public string? usuario_celular { get; set; }
        public string? usuario_correo { get; set; }
        public string? usuario_telefono { get; set; }
        public string? folio { get; set; }
        public string? fecha { get; set; }
        public string? cliente_nombre { get; set; }
        public string? cliente_correo { get; set; }
        public string? cliente_tel { get; set; }
        public string? unidad_nombre { get; set; }
        public string? unidad_modelo { get; set; }
        public string? unidad_serie { get; set; }
        public float? final_subtotal { get; set; }
        public float? final_iva { get; set; }
        public float? final_total { get; set; }
        public string? importe_letra { get; set; }
        public string? seccion { get; set; }
        public string? partida { get; set; }
        public string? descripcion { get; set; }
        public string? notas { get; set; }
        public string? codigo { get; set; }
        public float? ctd { get; set; }
        public float? preciounitario { get; set; }
        public float? subtotal { get; set; }
        public float? descuento { get; set; }
        public float? importe { get; set; }
        public string? id_agente { get; set; }
    }
}
