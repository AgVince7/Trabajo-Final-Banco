using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_Final_Banco
{
    public class Cotizacion
    {
        public string moneda { get; set; }
        public string casa { get; set; }
        public string nombre { get; set; }
        public float compra { get; set; }
        public float venta { get; set; }
        public DateTime fechaActualizacion { get; set; }
    }

}
