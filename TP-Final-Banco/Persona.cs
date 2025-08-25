using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace TP_Final_Banco
{
    internal abstract class Persona : IPersona
    {
        private string _nombre;
        private string _apellido;
        private long _dni;
        private DateTime _fechaNacimiento;
        private Direccion _direccion;
        private string _email;
        private int _contraseña;
        private float _sueldo;

        public string Nombre
        {
            get { return this._nombre; }
            set { this._nombre = value; }
        }
        public string Apellido
        {
            get { return this._apellido; }
            set { this._apellido = value; }
        }
        public long Dni
        {
            get { return this._dni; }
            set { this._dni = value; }
        }
        public DateTime FechaNacimiento
        {
            get { return this._fechaNacimiento; }
            set { this._fechaNacimiento = value; }
        }
        
        public int Edad
        {
            get
            {
                DateTime hoy = DateTime.Now;
                int edad = (int)(hoy - this.FechaNacimiento).TotalDays / 365;
                return edad;
            }
        }
        public Direccion Direccion
        {
            get { return this._direccion; }
            set { this._direccion = value; }
        }
        public string Email
        {
            get { return this._email; }
            set { this._email = value; }
        }
        public int Contraseña
        {
            get { return this._contraseña; }
            set
            {
                this._contraseña = value;
            }

        }
        public float Sueldo
        {
            get { return this._sueldo; }
            set { this._sueldo = value; }
        }

        public Persona(string nombre, string apellido, long dni, DateTime fechaNacimiento, Direccion direccion, string email, int contraseña, float sueldo)
        {
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Dni = dni;
            this.FechaNacimiento = fechaNacimiento;
            this.Direccion = direccion;
            this.Email = email;
            this.Contraseña = contraseña;
            this.Sueldo = sueldo;
        }
        public Persona()
        {
            this.Nombre = string.Empty;
            this.Apellido = string.Empty;
            this.Dni = 0;
            this.FechaNacimiento = DateTime.MinValue;
            this.Direccion = null;
            this.Email = string.Empty;
            this.Contraseña = 0;
            this.Sueldo = 0;
        }
        public string ObtenerNombreCompleto()
        {
            return $"{this.Nombre} {this.Apellido}";
        }
        public abstract void MostrarDatos();
    }
}
