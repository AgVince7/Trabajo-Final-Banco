using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_Final_Banco
{
    internal class CajaAhorroDolares
    {
        private float _montoDolares;

        public CajaAhorroDolares(float montoDolares)
        {
            this.MontoDolares = montoDolares;
        }

        public CajaAhorroDolares()
        {
            this.MontoDolares = 0;
        }
        public float MontoDolares
        {
            get { return _montoDolares; }
            set
            {
                if (value >= 0)
                {
                    _montoDolares = value;
                }
                else
                {
                    throw new ArgumentException("El monto en dólares no puede ser negativo.");
                }
            }
        }
    }
}
