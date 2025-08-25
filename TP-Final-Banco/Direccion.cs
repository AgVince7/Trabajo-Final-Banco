using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_Final_Banco
{
    internal class Direccion
    {
        private string _calle;
        private int _numero;
        private string _localidad;
        private string _provincia;

        public string Calle
        {
            get { return this._calle; }
            set { this._calle = value; }
        }
        public int Numero
        {
            get { return this._numero; }
            set { this._numero = value; }
        }
        public string Localidad
        {
            get { return this._localidad; }
            set { this._localidad = value; }
        }
        public string Provincia
        {
            get { return this._provincia; }
            set { this._provincia = value; }
        }

        public Direccion(string calle, int numero, string localidad, string provincia) 
        {
            this.Calle = calle;
            this.Numero = numero;
            this.Localidad = localidad;
            this.Provincia = provincia;
        }

        public string ObtenerDireccionCompleta()
        {
            return $"{this.Calle} {this.Numero}, {this.Localidad}, {this.Provincia}";
        }

    }
}
