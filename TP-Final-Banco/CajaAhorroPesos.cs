using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_Final_Banco
{
    internal class CajaAhorroPesos
    {
        private float _montoPesos;

        public CajaAhorroPesos(float montoPesos)
        {
            this.MontoPesos = montoPesos;
        }
        public CajaAhorroPesos()
        {
            this.MontoPesos = 0;
        }

        public float MontoPesos
        {
            get { return _montoPesos; }
            set
            {
                if (value >= 0)
                {
                    _montoPesos = value;
                }
                else
                {
                    throw new ArgumentException("El monto en pesos no puede ser negativo.");
                }
            }
        }
    }
}
